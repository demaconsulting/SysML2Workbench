## LintMark

### Purpose

LintMark (`DemaConsulting.LintMark`) lints and auto-fixes the Markdown files of the repository.

### Features Used

- **Lint**: reports Markdown files that break the rules of `.lintmark.yaml`.
- **Fix**: rewrites fixable problems in place (`--fix`).
- **Self-validation**: runs its built-in test suite and writes the results (`--validate --results`).

### Integration Pattern

LintMark is installed as a `dotnet` tool from the tool manifest. `lint.ps1` runs it in the CI merge gate and fails on
any finding; `fix.ps1` runs it with `--fix` locally. The quality-checks job runs the self-validation and stores
`artifacts/lintmark-self-validation.trx` as OTS evidence.
