## VersionMark

### Purpose

VersionMark (`DemaConsulting.VersionMark`) captures the versions of the tools each CI job uses and publishes them in the
Build Notes document.

### Features Used

- **Capture**: `--capture --job-id` records the tool versions configured in `.versionmark.yaml`.
- **Publish**: `--publish --report` writes the versions report.
- **Lint**: `--lint` validates `.versionmark.yaml`.
- **Self-validation**: runs its built-in test suite and writes the results (`--validate --results`).

### Integration Pattern

VersionMark is installed as a `dotnet` tool from the tool manifest. Each CI job captures its tool versions; the
build-docs job publishes them. The quality-checks, build, and build-docs jobs run the self-validation and store the TRX
results as OTS evidence.
