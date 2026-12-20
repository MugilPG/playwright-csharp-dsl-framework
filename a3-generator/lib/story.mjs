import fs from 'node:fs';

/** Reads a user story markdown file: "# Title", then a "## Acceptance Criteria" list. */
export function readStory(file) {
  const text = fs.readFileSync(file, 'utf8');
  const title = /^#\s+(.+)$/m.exec(text)?.[1]?.trim() ?? 'Untitled story';
  const section = text.split(/^##\s+Acceptance Criteria\s*$/im)[1] ?? '';
  const acs = [...section.matchAll(/^\s*(?:[-*]|\d+\.)\s+(.+)$/gm)].map((m, i) => ({ id: `AC-${i + 1}`, text: m[1].trim() }));
  if (!acs.length) throw new Error('Story needs a "## Acceptance Criteria" section with a bullet or numbered list.');
  return { title, acs, raw: text };
}
