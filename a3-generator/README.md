# A3-style AI test generator

An original, small tool: **user story → coverage check → test cases → validation gate → review.md → Playwright C# tests** that use this framework's DSL, page objects and settings.

Pipeline (`a3.mjs`):
1. `lib/scout.mjs` reads the repo: page objects, journeys, existing test names.
2. Coverage agent: marks each acceptance criterion full / partial / none, citing real existing tests.
3. Test-case agent: writes cases only for the gaps.
4. `lib/validate.mjs` (no AI): ids, duplicates, types, priorities, steps, every AC traced. Errors stop the run.
5. Author agent: writes C# using only the scouted DSL/pages. Output goes to `output/<story>/Generated`; `--write` copies it into `tests/PlaywrightDsl.Tests/Generated`.

## Run
```
cd a3-generator
node a3.mjs --story examples/user-story-checkout.md --mock --write   # offline, canned answers
$env:ANTHROPIC_API_KEY="..."                                           # live mode (key only from env)
node a3.mjs --story your-story.md                                      # optional: $env:A3_MODEL
node a3.mjs --story your-story.md --dry-run                            # show prompt, call nothing
```
Story format: `# Title` then `## Acceptance Criteria` bullets. Always review generated code before committing.

Status: tested offline with `--mock` (generated tests built and passed 4/4; validator rejects bad cases). Live API mode is written but untested.
