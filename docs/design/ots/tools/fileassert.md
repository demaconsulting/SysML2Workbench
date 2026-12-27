## FileAssert

### Purpose

FileAssert (`DemaConsulting.FileAssert`) checks generated files against the assertions in `.fileassert.yaml`.

### Features Used

- **Tagged assertion groups**: each CI step runs the tests of one tag (for example `design` or `sonarscanner`) and
  writes TRX results.
- **File, text, HTML, XML, and PDF assertions**: existence, size, structure, and content of the generated documents and
  diagrams.
- **Self-validation**: runs its built-in test suite and writes the results (`--validate --results`).

### Integration Pattern

FileAssert is installed as a `dotnet` tool from the tool manifest. The build job checks the SonarScanner report-task
file, and the build-docs job checks each document after it is generated; the TRX results are the OTS evidence for
PrintMark, SbomMark, SysML2Tools rendering, and SonarScanner. The build-docs job also runs the FileAssert
self-validation (`artifacts/fileassert-self-validation.trx`).
