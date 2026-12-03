## SarifMark

### Verification Approach

The build-docs job runs `dotnet sarifmark --validate --results artifacts/sarifmark-self-validation.trx` before it
reports the CodeQL results, exercising the built-in test suite and recording the results for ReqStream. A passing
pipeline run with every named test passing is the evidence.

### Test Scenarios

**SarifMark_SarifReading**: confirms `SarifMark-Report`.

**SarifMark_MarkdownReportGeneration**: confirms `SarifMark-Report`.
