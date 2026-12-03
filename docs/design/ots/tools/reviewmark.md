## ReviewMark

### Purpose

ReviewMark (`DemaConsulting.ReviewMark`) generates the review plan and review report from `.reviewmark.yaml` and
validates that configuration.

### Features Used

- **Review plan and report**: `--plan` and `--report` write the Code Review Plan and Code Review Report sources.
- **Lint**: `--lint` validates `.reviewmark.yaml`.
- **Self-validation**: runs its built-in test suite and writes the results (`--validate --results`).

### Integration Pattern

ReviewMark is installed as a `dotnet` tool from the tool manifest. `lint.ps1` runs `--lint` in the CI merge gate. The
build-docs job runs the self-validation (`artifacts/reviewmark-self-validation.trx`) and then writes the plan and
report.
