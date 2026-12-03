## VersionMark

### Verification Approach

The quality-checks, build, and build-docs jobs run `dotnet versionmark --validate --results ...`, exercising the
built-in test suite and recording the results for ReqStream. A passing pipeline run with every named test passing is the
evidence.

### Test Scenarios

**VersionMark_CapturesVersions**: confirms `VersionMark-Report`.

**VersionMark_GeneratesMarkdownReport**: confirms `VersionMark-Report`.
