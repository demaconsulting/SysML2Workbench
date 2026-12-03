## BuildMark

### Verification Approach

The build-docs job runs `dotnet buildmark --validate --results artifacts/buildmark-self-validation.trx` before it
generates the build notes, exercising the built-in test suite and recording the results for ReqStream. A passing
pipeline run with every named test passing is the evidence.

### Test Scenarios

**BuildMark_MarkdownReportGeneration**: confirms `BuildMark-ReportGeneration`.

**BuildMark_GitIntegration**: confirms `BuildMark-ReportGeneration`.

**BuildMark_IssueTracking**: confirms `BuildMark-ReportGeneration`.
