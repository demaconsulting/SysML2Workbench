## ReviewMark

### Verification Approach

The build-docs job runs `dotnet reviewmark --validate --results artifacts/reviewmark-self-validation.trx` before it
writes the review plan and report, exercising the built-in test suite and recording the results for ReqStream. A passing
pipeline run with every named test passing is the evidence.

### Test Scenarios

**ReviewMark_ReviewPlanGeneration**: confirms `ReviewMark-PlanAndReport`.

**ReviewMark_ReviewReportGeneration**: confirms `ReviewMark-PlanAndReport`.

**ReviewMark_Lint**: confirms `ReviewMark-Lint`.
