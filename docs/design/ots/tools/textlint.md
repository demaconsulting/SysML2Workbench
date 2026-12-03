## TextLint

### Purpose

TextLint (`DemaConsulting.TextLint.Tool`) spell-checks the documentation, configuration, and source files listed in
`.textlint.yaml`.

### Features Used

- **Spell checking** with the technical-term dictionary of `.textlint.yaml`.
- **Self-validation**: runs its built-in test suite and writes the results (`--validate --results`).

### Integration Pattern

TextLint is installed as a `dotnet` tool from the tool manifest. `lint.ps1` runs it in the CI merge gate and fails on
any finding. The quality-checks job runs the self-validation and stores `artifacts/textlint-self-validation.trx` as OTS
evidence.
