# OTS Verification

## Verification Strategy

SysML2Workbench is a thin shell over several OTS components, so OTS verification is planned as
an evidence package that combines vendor maturity with repository-local evidence. Each OTS item is
verified according to its category:

- **Runtime OTS items** ship with the application and are verified by integration tests under
  `test/OtsSoftwareTests/` (one test file per item) that exercise only the APIs and workflows that
  SysML2Workbench actually depends on: Avalonia, AvaloniaEdit, CommunityToolkit.Mvvm, Dock,
  Material.Icons.Avalonia, DemaConsulting.Rendering, Svg.Controls.Skia.Avalonia, and SysML2Tools.
- **OTS tools** never ship and are verified by the evidence they produce in CI: their own
  self-validation results (`--validate --results`), FileAssert checks of the outputs of tools without
  self-validation (Pandoc, WeasyPrint, SonarScanner), or, for the xUnit and Appium test frameworks, the
  test run itself. Their verification documents are in `ots/tools/`.

## Qualification Evidence

Each OTS item will be considered fit for purpose when the repository holds current integration
and usage design documentation, the planned OTS integration tests pass, and any
dependency-specific release notes or vendor documentation have been reviewed for the features used by
SysML2Workbench. For `XUnit`, qualification evidence focuses on successful test discovery,
execution, and reporting of the repository's own tests rather than business-function behavior.

## Regression Approach

When any OTS package version changes, the planned response is to re-run the full local OTS test
suite, re-run affected local system or subsystem tests, and review upstream release notes for
behavioral or API changes that could alter verification assumptions. Any changed dependency that
invalidates existing test coverage will trigger updates to the relevant OTS and local
verification documents before the upgrade is accepted.
