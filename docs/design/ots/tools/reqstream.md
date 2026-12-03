## ReqStream

### Purpose

ReqStream (`DemaConsulting.ReqStream`) publishes the requirements, justifications, and trace matrix, and enforces that
every requirement is tested and traced to a root.

### Features Used

- **Requirements processing**: reads `requirements.yaml` and its includes.
- **Trace matrix**: links requirements to the TRX results of every CI job.
- **Enforcement and lint**: `--enforce` fails on untested or orphaned requirements; `--lint` validates the files.
- **Self-validation**: runs its built-in test suite and writes the results (`--validate --results`).

### Integration Pattern

ReqStream is installed as a `dotnet` tool from the tool manifest. `lint.ps1` runs `--lint --enforce` in the CI merge
gate. The build-docs job runs the self-validation (`artifacts/reqstream-self-validation.trx`) and then publishes the
documents with `--enforce` from the TRX results of all jobs.
