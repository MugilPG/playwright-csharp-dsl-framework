#!/usr/bin/env node
import fs from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';
import { ask } from './lib/llm.mjs';
import { scout } from './lib/scout.mjs';
import { readStory } from './lib/story.mjs';
import { validate } from './lib/validate.mjs';
import { renderReview } from './lib/render.mjs';

const here = path.dirname(fileURLToPath(import.meta.url));
const repoRoot = path.resolve(here, '..');
const arg = (n, d) => { const i = process.argv.indexOf(`--${n}`); return i < 0 ? d : (process.argv[i + 1]?.startsWith('--') || i + 1 >= process.argv.length ? true : process.argv[i + 1]); };
const flag = (n) => process.argv.includes(`--${n}`);
const prompt = (n) => fs.readFileSync(path.join(here, 'prompts', `${n}.md`), 'utf8');

const storyFile = arg('story');
if (!storyFile || storyFile === true) {
  console.log('Usage: node a3.mjs --story <story.md> [--mock] [--dry-run] [--write]\n  --mock     run offline with canned answers (no API key)\n  --dry-run  print what would be sent, call nothing\n  --write    copy generated tests into tests/PlaywrightDsl.Tests/Generated');
  process.exit(1);
}
const mock = flag('mock');
const story = readStory(storyFile);
const slug = path.basename(storyFile, '.md');
const outDir = path.join(here, 'output', slug);
fs.mkdirSync(outDir, { recursive: true });

console.log(`Story: ${story.title} (${story.acs.length} acceptance criteria)`);

// 1. Scout the repo: what DSL, pages, journeys and tests exist
const brief = scout(repoRoot);
fs.writeFileSync(path.join(outDir, 'repo-brief.json'), JSON.stringify(brief, null, 2));
console.log(`Scout: ${Object.keys(brief.pages).length} page objects, ${brief.journeys.length} journeys, ${brief.existingTests.length} existing tests`);

const storyText = story.acs.map((a) => `${a.id}: ${a.text}`).join('\n');
const covUser = `Story: ${story.title}\n\nAcceptance criteria:\n${storyText}\n\nExisting tests:\n${brief.existingTests.join('\n')}`;
if (flag('dry-run')) { console.log('--- coverage prompt ---\n' + prompt('coverage') + '\n' + covUser); process.exit(0); }

// 2. Coverage analysis (agent 1)
const coverage = await ask({ stage: 'coverage', system: prompt('coverage'), user: covUser, mock });
fs.writeFileSync(path.join(outDir, 'coverage.json'), JSON.stringify(coverage, null, 2));
const gaps = coverage.acs.filter((c) => c.status !== 'full');
console.log(`Coverage: ${coverage.acs.map((c) => `${c.id}=${c.status}`).join(', ')}`);
if (!gaps.length) { console.log('Every AC is already covered. Nothing to generate.'); process.exit(0); }

// 3. Test cases for the gaps (agent 2)
const tcUser = `${covUser}\n\nCoverage result:\n${JSON.stringify(coverage)}`;
const { testcases } = await ask({ stage: 'testcases', system: prompt('testcases'), user: tcUser, mock });

// 4. Validation gate
const check = validate(story, testcases);
fs.writeFileSync(path.join(outDir, 'testcases.json'), JSON.stringify(testcases, null, 2));
fs.writeFileSync(path.join(outDir, 'review.md'), renderReview(story, coverage, testcases, check));
console.log(`Test cases: ${testcases.length} (${testcases.filter((t) => t.lane !== 'manual').length} automatable). Validation: ${check.errors.length} errors, ${check.warnings.length} warnings`);
check.warnings.forEach((w) => console.log('  warning: ' + w));
if (check.errors.length) { check.errors.forEach((e) => console.log('  ERROR: ' + e)); console.log('Stopped: fix the errors above (see output/' + slug + '/review.md).'); process.exit(2); }

// 5. Author Playwright C# tests for automatable cases (agent 3)
const auto = testcases.filter((t) => t.lane === 'ui' || t.lane === 'api');
if (!auto.length || flag('no-author')) { console.log('Authoring skipped.'); process.exit(0); }
const authUser = `Repo brief (use ONLY these):\n${JSON.stringify(brief)}\n\nTest cases to automate:\n${JSON.stringify(auto)}`;
const authored = await ask({ stage: 'author', system: prompt('author'), user: authUser, mock });
const genDir = path.join(outDir, 'Generated');
fs.mkdirSync(genDir, { recursive: true });
for (const f of authored.files) fs.writeFileSync(path.join(genDir, path.basename(f.path)), f.content);
(authored.skipped ?? []).forEach((s) => console.log(`  skipped ${s.id}: ${s.reason}`));
console.log(`Authored ${authored.files.length} file(s) in ${path.relative(process.cwd(), genDir)}`);

if (flag('write')) {
  const dest = path.join(repoRoot, 'tests', 'PlaywrightDsl.Tests', 'Generated');
  fs.mkdirSync(dest, { recursive: true });
  for (const f of authored.files) fs.writeFileSync(path.join(dest, path.basename(f.path)), f.content);
  console.log(`Copied into ${path.relative(process.cwd(), dest)}. Review the code, then run: dotnet test`);
} else console.log('Review the files, then re-run with --write to copy them into the test project.');
