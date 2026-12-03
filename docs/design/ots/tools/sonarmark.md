## SonarMark

### Purpose

SonarMark (`DemaConsulting.SonarMark`) retrieves the SonarCloud quality gate, issues, and hotspots of the analysis and
writes the SonarCloud section of the Code Quality document.

### Features Used

- **SonarCloud retrieval and Markdown report**: `--server`, `--project-key`, `--branch`, `--token`, `--report`, and
  `--depth`.
- **Self-validation**: runs its built-in test suite and writes the results (`--validate --results`).

### Integration Pattern

SonarMark is installed as a `dotnet` tool from the tool manifest. The build-docs job runs the self-validation
(`artifacts/sonarmark-self-validation.trx`) and then writes the report, authenticated by the `SONAR_TOKEN` secret.
