import fs from 'node:fs';
import path from 'node:path';

function walk(dir, ext, out = []) {
  if (!fs.existsSync(dir)) return out;
  for (const e of fs.readdirSync(dir, { withFileTypes: true })) {
    if (['bin', 'obj', 'node_modules', 'Generated'].includes(e.name)) continue;
    const p = path.join(dir, e.name);
    e.isDirectory() ? walk(p, ext, out) : p.endsWith(ext) && out.push(p);
  }
  return out;
}

/**
 * "Scout": surveys the framework repo so generated code uses what already exists.
 * Returns the DSL methods, page-object selectors, journeys and existing test names.
 */
export function scout(repoRoot) {
  const read = (f) => fs.readFileSync(f, 'utf8');
  const dslDir = path.join(repoRoot, 'src', 'PlaywrightDsl.Core', 'Dsl');
  const dsl = {};
  for (const f of walk(dslDir, '.cs')) {
    for (const m of read(f).matchAll(/public (?:async )?(?:Task(?:<[^>]+>)?|UiDsl|ApiDsl|FrameDsl) (\w+)\(([^)]*)\)/g)) {
      const cls = /class (\w+)/.exec(read(f))?.[1] ?? path.basename(f);
      (dsl[path.basename(f, '.cs')] ??= []).push(`${m[1]}(${m[2]})`);
    }
  }
  const pages = {};
  for (const f of walk(path.join(repoRoot, 'src', 'PlaywrightDsl.Core', 'Pages'), '.cs')) {
    let cur = null;
    for (const line of read(f).split('\n')) {
      const c = /static class (\w+)/.exec(line); if (c) { cur = c[1]; pages[cur] = []; continue; }
      const k = /public (?:const string|static string) (\w+)(?:\(([^)]*)\))?/.exec(line);
      if (k && cur) pages[cur].push(k[2] !== undefined ? `${k[1]}(${k[2]})` : k[1]);
    }
  }
  const journeys = [];
  for (const f of walk(path.join(repoRoot, 'src', 'PlaywrightDsl.Core', 'Workflows'), '.cs'))
    for (const m of read(f).matchAll(/string Name => "(\w+)"/g)) journeys.push(m[1]);
  const existingTests = [];
  for (const f of walk(path.join(repoRoot, 'tests'), '.cs'))
    for (const m of read(f).matchAll(/\[Test\][\s\S]*?(?:Task|void)\s+(\w+)\(/g)) existingTests.push(m[1]);
  return { dsl, pages, journeys, existingTests };
}
