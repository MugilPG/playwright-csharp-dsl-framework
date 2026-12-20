export function renderReview(story, coverage, tcs, check) {
  const L = [`# ${story.title}`, '', '## Coverage', '', '| AC | Text | Status | Evidence |', '|---|---|---|---|'];
  for (const c of coverage.acs) L.push(`| ${c.id} | ${story.acs.find((a) => a.id === c.id)?.text ?? ''} | ${c.status} | ${c.evidence ?? ''} |`);
  L.push('', '## Test cases', '');
  for (const t of tcs) {
    L.push(`### ${t.id} ${t.title}`, `Type: ${t.type} | Priority: ${t.priority} | Lane: ${t.lane} | ACs: ${t.acIds.join(', ')}`, '');
    t.steps.forEach((s, i) => L.push(`${i + 1}. ${s.action}  \n   Expected: ${s.expected}`));
    L.push('');
  }
  L.push('## Validation', '', ...(check.errors.length ? check.errors.map((e) => `- ERROR: ${e}`) : ['- No errors']), ...check.warnings.map((w) => `- warning: ${w}`), '');
  return L.join('\n');
}
