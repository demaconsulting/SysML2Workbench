## SonarScanner

### Verification Approach

SonarScanner has no self-validation. After the `end` step, the build job runs `dotnet fileassert sonarscanner`, whose
`SonarScanner_AnalysisSubmitted` test asserts that the scanner wrote `.sonarqube/**/report-task.txt` with a `ceTaskId=`
entry naming the submitted analysis task. A passing pipeline run with every named test passing is the evidence.

### Test Scenarios

**SonarScanner_AnalysisSubmitted**: confirms `SonarScanner-Analysis`.
