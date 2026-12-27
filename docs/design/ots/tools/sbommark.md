## SbomMark

### Purpose

SbomMark (`DemaConsulting.SbomMark.MSBuild` and `DemaConsulting.SbomMark.Tool`) gives every SysML2Workbench
distribution its software bill of materials (SBOM): a CycloneDX 1.6 and an SPDX 2.3 document that describe the
distribution, the components it ships, and its files. Consumers can use them to inventory the dependencies of a release
and to match them against vulnerability and license data.

### Features Used

- **Installer SBOMs**: the MSBuild package writes the SBOMs of the MSI installer next to the `.msi` after the WiX
  build, from the administrative image of the installer (the bytes that it installs) and the restore graph of the
  published application.
- **Zip SBOMs**: `sbommark generate --folder` writes the SBOMs of the published folder of each zip distribution, with
  the restore graph of the Desktop project for the packages that the single-file application bundles.
- **Decoration** (`src/DemaConsulting.SysML2Workbench.Desktop/sbom-decoration.yaml`), which declares the MIT license of
  the application that its project files do not state.
- **Conformance evaluation** against the NTIA 2021 minimum elements (`SbomMarkConformance` for the installer,
  `--conformance` for the zips) and conformance checking (`sbommark check --profile ntia-2021`, and
  `bsi-tr-03183-2` for information).
- **The dependency report** (`sbommark report`) included in the Build Notes.
- **Self-validation** (`--validate`).

### Integration Pattern

The MSBuild package is a build-time package reference (`PrivateAssets="all"`) of the installer project, so it never
becomes part of the installer; the installer project sets the identity (random under the project's namespace base), the
supplier, the payload folder, and the restore graph. The tool is installed as a `dotnet` tool from the tool manifest.
The build job writes the SBOMs of each zip right after its publish, because the restore graph that SbomMark reads
belongs to the runtime of the latest publish, checks all of them with `sbommark check --profile ntia-2021`, reports the
BSI TR-03183-2 status for information, and asserts them with FileAssert. The build-docs job runs the self-validation and
writes the dependency report of the installer SBOM, including the build-time components, for the Build Notes.
