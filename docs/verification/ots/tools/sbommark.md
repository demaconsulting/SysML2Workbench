## SbomMark

### Verification Approach

The build job runs `dotnet sbommark --validate --results artifacts/sbommark-self-validation-{os}.trx`, which exercises
SBOM generation in both formats, conformance checking, and the dependency report. It then checks the SBOMs of the
installer and of every zip against the NTIA 2021 profile (a finding fails the build) and runs FileAssert, which asserts
that one CycloneDX and one SPDX SBOM exist next to the installer and for each zip runtime, and list the bundled
packages. The build-docs job writes the dependency report, which FileAssert checks in the Build Notes. A passing
pipeline run with every named test passing is the evidence.

### Test Scenarios

**SbomMarkTool_GenerateBothFormats**: confirms `SbomMark-ReleaseSboms`.

**SbomMarkTool_CheckPassesCleanDocument**: confirms `SbomMark-ReleaseSboms`.

**SbomMarkTool_ReportDependencies**: confirms `SbomMark-ReleaseSboms`.

**SbomMark_InstallerSboms**: confirms `SbomMark-ReleaseSboms`.

**SbomMark_ZipSboms_WinX64**: confirms `SbomMark-ReleaseSboms`.

**SbomMark_ZipSboms_LinuxX64**: confirms `SbomMark-ReleaseSboms`.

**SbomMark_ZipSboms_OsxX64**: confirms `SbomMark-ReleaseSboms`.

**SbomMark_ZipSboms_OsxArm64**: confirms `SbomMark-ReleaseSboms`.

**SbomMark_ReportBuildDependencies**: confirms `SbomMark-ReleaseSboms`.
