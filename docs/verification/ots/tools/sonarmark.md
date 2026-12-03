## SonarMark

### Verification Approach

The build-docs job runs `dotnet sonarmark --validate --results artifacts/sonarmark-self-validation.trx` before it writes
the SonarCloud report, exercising the built-in test suite and recording the results for ReqStream. A passing pipeline
run with every named test passing is the evidence.

### Test Scenarios

**SonarMark_QualityGateRetrieval**: confirms `SonarMark-Report`.

**SonarMark_IssuesRetrieval**: confirms `SonarMark-Report`.

**SonarMark_HotSpotsRetrieval**: confirms `SonarMark-Report`.

**SonarMark_MarkdownReportGeneration**: confirms `SonarMark-Report`.
