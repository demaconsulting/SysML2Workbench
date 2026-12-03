## SarifMark

### Purpose

SarifMark (`DemaConsulting.SarifMark`) converts the CodeQL SARIF results into the CodeQL section of the Code Quality
document.

### Features Used

- **SARIF reading and Markdown report**: `--sarif`, `--report`, `--heading`, and `--depth`.
- **Self-validation**: runs its built-in test suite and writes the results (`--validate --results`).

### Integration Pattern

SarifMark is installed as a `dotnet` tool from the tool manifest. The build-docs job runs the self-validation
(`artifacts/sarifmark-self-validation.trx`) and then reports `artifacts/csharp.sarif` from the CodeQL job.
