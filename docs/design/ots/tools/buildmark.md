## BuildMark

### Purpose

BuildMark (`DemaConsulting.BuildMark`) writes the build notes of each release from the GitHub repository and workflow
metadata.

### Features Used

- **Build notes report**: `--build-version` and `--report` write `docs/build_notes/generated/build_notes.md`.
- **Self-validation**: runs its built-in test suite and writes the results (`--validate --results`).

### Integration Pattern

BuildMark is installed as a `dotnet` tool from the tool manifest. The build-docs job runs its self-validation
(`artifacts/buildmark-self-validation.trx`) and then generates the build notes with `--depth 1`, authenticated by the
`GH_TOKEN` of the workflow.
