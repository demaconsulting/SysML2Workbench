## ReqStream

### Verification Approach

The build-docs job runs `dotnet reqstream --validate --results artifacts/reqstream-self-validation.trx` before it
publishes the requirements documents with `--enforce`, exercising the built-in test suite and recording the results for
ReqStream itself. A passing pipeline run with every named test passing is the evidence.

### Test Scenarios

**ReqStream_RequirementsProcessing**: confirms `ReqStream-RequirementsProcessing`.

**ReqStream_ReportExport**: confirms `ReqStream-RequirementsProcessing`.

**ReqStream_TraceMatrix**: confirms `ReqStream-TraceMatrix`.

**ReqStream_EnforcementMode**: confirms `ReqStream-Enforcement`.

**ReqStream_OrphanDetection**: confirms `ReqStream-Enforcement`.

**ReqStream_Lint**: confirms `ReqStream-Enforcement`.
