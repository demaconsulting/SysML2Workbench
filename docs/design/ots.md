# OTS Dependencies

SysML2Workbench adopts a thin-shell strategy: local code orchestrates mature
external libraries instead of reimplementing parsing, layout, rendering, UI,
or test-framework concerns. Each OTS item is documented individually: runtime OTS items in the
`ots/` folder and OTS tools in `ots/tools/`, while this section captures the common selection,
upgrade, integration, and qualification rules applied across the repository.

## Runtime OTS Items

Runtime OTS items are linked into the application and ship with it. They are parts of the system in
`docs/sysml2/model/ots.sysml`, and each unit that uses one declares a dependency on it:

- Avalonia (*avalonia.md*) — desktop UI framework, including the DataGrid control
- AvaloniaEdit (*avaloniaedit.md*) — read-only, syntax-highlighted text editor
- CommunityToolkit.Mvvm (*communitytoolkit-mvvm.md*) — observable view-model properties
- Dock (*dock.md*) — dockable panel layout
- Material.Icons.Avalonia (*material-icons.md*) — Material Design icons
- DemaConsulting.Rendering (*rendering.md*) — SVG rendering of diagram layouts
- Svg.Controls.Skia.Avalonia (*svg-skia.md*) — SVG display in Avalonia
- SysML2Tools (*sysml2-tools.md*) — SysML v2 parsing, resolution, query, and layout

## OTS Tools

OTS tools build, test, and document the application but never ship. They are parts of the
`Toolchain` in `docs/sysml2/model/tools.sysml`, and their design documents are in `ots/tools/`:

![OTS Tools](ToolchainView.svg)

- Appium (*appium.md*) — desktop UI automation for the integration tests
- BuildMark (*buildmark.md*) — build-notes documentation tool
- CanvasNet (*canvasnet.md*) — README hero image rendering tool
- FileAssert (*fileassert.md*) — document assertion tool
- LintMark (*lintmark.md*) — Markdown lint and auto-fix tool
- PrintMark (*printmark.md*) — Markdown-to-PDF document compiler
- ReqStream (*reqstream.md*) — requirements traceability tool
- ReviewMark (*reviewmark.md*) — file review enforcement tool
- SarifMark (*sarifmark.md*) — SARIF report conversion tool
- SbomMark (*sbommark.md*) — software bill of materials (SBOM) tool
- SonarMark (*sonarmark.md*) — SonarCloud quality report tool
- SonarScanner (*sonarscanner.md*) — SonarCloud analysis submission tool
- SysML2Tools (*sysml2tools.md*) — architecture model lint and diagram rendering tool
- TextLint (*textlint.md*) — spell-checking tool
- VersionMark (*versionmark.md*) — tool-version documentation tool
- xUnit (*xunit.md*) — unit-testing framework
- YamlLint (*yamllint.md*) — YAML lint and auto-fix tool

## Selection Criteria

OTS items are selected only when their licenses are compatible with
distribution of the repository and any downstream internal reuse. Preference is
given to dependencies with clear public documentation, active maintenance, and
enough maturity to avoid forcing the local system to compensate for unstable
behavior. Security posture is reviewed through the dependency's public issue
history, release practices, and the absence of known unacceptable
vulnerabilities for the intended desktop-only usage. Where vendor or upstream
self-validation evidence exists, it is used as supporting evidence, but the
repository still requires local integration design and verification for the
specific consumed features.

## Version Management Policy

OTS upgrades are initiated through normal dependency maintenance activity,
including manual review of new releases and any automated update proposals
adopted by the repository. Changes that alter public APIs, hosting patterns,
layout behavior, or test semantics trigger a design review of the affected
integration documents before adoption. Reproducible builds are maintained
through pinned package references and the repository's checked-in dependency
configuration rather than ad hoc workstation state.

## General Integration Approach

OTS items are consumed through narrow integration seams. SysML2Tools and
DemaConsulting.Rendering are wrapped behind local units that translate
workspace or view state into library calls. Avalonia is used as the application
shell and control layer, with Dock providing the resizable, floatable,
closable panel-docking layout for that shell, CommunityToolkit.Mvvm
supplying observable-property generation for the Dock panel view models, and
AvaloniaEdit providing the read-only, syntax-highlighted text editor control
used by the source-text viewer document tabs, with Material.Icons.Avalonia drawing its icons and
Svg.Controls.Skia.Avalonia displaying its SVG diagrams, but subsystem responsibilities
remain in local units rather than in code-behind spread across the UI. The OTS
tools, including xUnit and Appium, are confined to the build, verification, and
documentation pipeline and do not participate in runtime behavior. Across all items, the local code treats OTS
failures as diagnosable events: exceptions are surfaced to the shell, and
notable integration faults are logged through the local rolling logger.

## Qualification Strategy

OTS items are qualified through a combination of upstream maturity evidence and
local verification targeted at the actually consumed features. Before accepting
an upgrade, maintainers review breaking-change notes, security advisories, and
any behavioral areas directly exercised by the repository's tests.
Runtime-facing dependencies are further qualified by exercising representative
workspace load, rendering, and UI flows. OTS tools are qualified by the evidence they produce in CI:
their self-validation results, FileAssert checks of their outputs, or, for the xUnit and Appium test
frameworks, the test run itself.
