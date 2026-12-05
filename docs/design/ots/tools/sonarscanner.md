## SonarScanner

### Purpose

SonarScanner for .NET (`dotnet-sonarscanner`) submits the static analysis and code coverage of the build to SonarCloud,
whose results SonarMark reports.

### Features Used

- **Begin step**: configures the build to collect analyzer results and the OpenCover coverage files
  (`coverage.opencover.*.xml`, written by `coverlet.MTP` during the tests).
- **End step**: uploads the analysis to SonarCloud and writes a `report-task.txt` file that names the submitted analysis
  task.

### Integration Pattern

SonarScanner is installed as a `dotnet` tool from the tool manifest. The CI build job runs `begin` before the build and
`end` after the tests, authenticated by the `SONAR_TOKEN` secret. The tool has no self-validation, so the build job then
runs `dotnet fileassert sonarscanner`, which asserts that `report-task.txt` exists under `.sonarqube/` and names the
analysis task, and stores the results as OTS evidence.
