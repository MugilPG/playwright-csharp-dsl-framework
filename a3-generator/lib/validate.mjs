/** Validation gate: errors block writing code; warnings are shown. */
export function validate(story, testcases) {
  const errors = [], warnings = [];
  const ids = new Set(), titles = new Set(), covered = new Set();
  for (const tc of testcases) {
    if (!/^TC-\d+/.test(tc.id ?? '')) errors.push(`Bad id: ${tc.id}`);
    if (ids.has(tc.id)) errors.push(`Duplicate id ${tc.id}`); ids.add(tc.id);
    if (titles.has(tc.title)) errors.push(`Duplicate title: ${tc.title}`); titles.add(tc.title);
    if (!['Positive', 'Negative', 'Edge', 'Boundary'].includes(tc.type)) errors.push(`${tc.id}: unknown type ${tc.type}`);
    if (![1, 2, 3, 4].includes(tc.priority)) errors.push(`${tc.id}: priority must be 1-4`);
    if (!['ui', 'api', 'manual'].includes(tc.lane)) errors.push(`${tc.id}: lane must be ui, api or manual`);
    if (!tc.steps?.length) errors.push(`${tc.id}: no steps`);
    for (const s of tc.steps ?? []) if (!s.action || !s.expected) errors.push(`${tc.id}: every step needs action and expected`);
    if ((tc.steps?.length ?? 0) < 3) warnings.push(`${tc.id}: fewer than 3 steps`);
    if (!tc.acIds?.length) errors.push(`${tc.id}: not traced to any acceptance criterion`);
    for (const a of tc.acIds ?? []) { covered.add(a); if (!story.acs.some((x) => x.id === a)) errors.push(`${tc.id}: unknown AC ${a}`); }
  }
  for (const ac of story.acs) if (!covered.has(ac.id)) warnings.push(`${ac.id} has no generated test (check coverage report: it may already be covered)`);
  return { errors, warnings };
}
