# SysML2Workbench

[![GitHub forks][badge-forks]][link-forks]
[![GitHub stars][badge-stars]][link-stars]
[![GitHub contributors][badge-contributors]][link-contributors]
[![License][badge-license]][link-license]
[![Build][badge-build]][link-build]
[![Quality Gate][badge-quality]][link-quality]
[![Security][badge-security]][link-security]
[![Release][badge-release]][link-release]

![SysML2Workbench banner: the SysML2Workbench name with the tagline 'Every model, opened. Every view, drawn.' and the menu command 'File > Open Folder... models/'. SysML v2 files, model folders, element picks from the element picker, and external file changes such as a git pull flow on curved arrows into the SysML2Workbench desktop app, and arrows lead out to pan-and-zoom block diagrams, SysML view text from Copy as SysML, a diagnostics list of unresolved references and other problems, and query results copied as Markdown or JSON][hero]

A cross-platform desktop viewer and GUI custom-view builder for SysML v2
models, built on the SysML2Tools rendering engine.

SysML2Workbench opens a folder of `.sysml` files as a live workspace, renders
the same predefined diagrams (General, Interconnection, State Transition,
Action Flow, Sequence, and Grid) produced by the SysML2Tools CLI in an
interactive pan/zoom viewer, and lets you build ad-hoc custom views through a
GUI - picking a view kind, multi-selecting target elements, and optionally
filtering - without hand-writing SysML `view` syntax. Custom views can be
exported as copy-pasteable SysML `view ... expose ...` text to promote them
into a permanent model file, and any workspace `.sysml` file's raw source
text can be opened read-only, with syntax highlighting, by double-clicking
it in the workspace tree. A live-updating diagnostics panel surfaces parser
and reference-resolution problems across the whole workspace, a status bar
along the bottom of the window summarizes whichever document tab is active,
and a local rolling log file is written for bug-report attachments.

The diagram below shows how you use SysML2Workbench end to end: open a
workspace, browse the model, render diagrams, then check diagnostics and
export view text, query results, or the log file.

![SysML2Workbench workflow in four steps: 1. open a workspace with File > Open Folder, File > Open File, or drag and drop, with live reload on external changes; 2. browse the model in the Workspace panel, Predefined Views list, read-only raw source text, and Query > Run Query; 3. render diagrams in tabs with pan and zoom, or build custom views with the Custom View Builder and element picker; 4. check the Diagnostics panel and export with Copy as SysML, Copy as Markdown or JSON, and the local log file for bug reports](https://raw.githubusercontent.com/demaconsulting/SysML2Workbench/main/docs/images/workflow.png)

This is a **Phase 0, read-only** release: there is no git integration, no
text/structural editing, no telemetry, and custom views are session-only until
exported as text. See [docs/design/introduction.md](docs/design/introduction.md)
for the full scope and [docs/user_guide/](docs/user_guide/) for usage
instructions.

## Getting Started

Requires the [.NET 10 SDK](https://dotnet.microsoft.com/download).

```powershell
dotnet run --project src/DemaConsulting.SysML2Workbench.Desktop
```

See [docs/user_guide/getting_started.md](docs/user_guide/getting_started.md)
for a walkthrough of opening a workspace, browsing predefined views, and
building a custom view.

## Repository Layout

- `src/DemaConsulting.SysML2Workbench/` - shared application project (all
  subsystems: workspace, view catalog, view builder, layout/rendering,
  diagnostics panel, logging, element picker, app shell).
- `src/DemaConsulting.SysML2Workbench.Desktop/` - desktop platform head
  (Windows/Linux/macOS entry point).
- `test/DemaConsulting.SysML2Workbench.Tests/` - unit and subsystem-level
  tests mirroring `src/`.
- `test/DemaConsulting.SysML2Workbench.UiTests/` - headless, in-process
  Avalonia UI tests (view/view-model interaction, no real window).
- `test/DemaConsulting.SysML2Workbench.IntegrationTests/` - Appium/AT-SPI-driven
  end-to-end tests against the compiled Desktop application (Windows, macOS,
  and Linux; CI runs the Windows job today; requires a running automation
  server - see "Building and Testing" below).
- `test/OtsSoftwareTests/` - integration tests for the off-the-shelf (OTS)
  dependencies (SysML2Tools, Rendering, Avalonia, xUnit).
- `docs/` - requirements (`docs/reqstream/`), design (`docs/design/`),
  verification (`docs/verification/`), the SysML2 architecture model
  (`docs/sysml2/`), and the [user guide](docs/user_guide/).

## Building and Testing

```powershell
pwsh ./build.ps1 -All       # restore, build, and run the unit/headless test suite
pwsh ./build.ps1 -Changed   # only the test projects the changes affect
pwsh ./fix.ps1 -All         # auto-fix formatting
pwsh ./lint.ps1 -All        # lint and compliance checks (what CI runs)
```

Each script requires a scope: with no arguments it prints its usage and exits 1, and
`-Help` prints the usage and exits 0. `-Changed` and `-Project` (build) or `-Check`
(lint and fix) focus a run, and `-DryRun` prints the selection without running anything.
`build.ps1 -All` and CI's cross-platform build
job both run `dotnet test --filter-not-trait "Category=Integration"`, so
`test/DemaConsulting.SysML2Workbench.IntegrationTests`' Appium-driven tests
are excluded from that default test run. That tier runs for real in CI's
dedicated `appium-windows-integration-tests` job (`windows-latest`), and can
also be run locally on Windows, macOS, or Linux by opting in with
`pwsh ./build.ps1 -IntegrationTest` (alone, or added to a scope, for example
`-All -IntegrationTest`), which delegates to `run-under-appium.ps1`:
on Windows/macOS it installs Appium and the NovaWindows/Mac2 driver, publishes
the Desktop application, starts and polls a local Appium server, runs the
tests, and always stops the server afterward; on Linux it publishes the
Desktop application and delegates the whole test run to the pre-installed
`selenium-webdriver-at-spi-run` wrapper (see `docs/design/ots/tools/appium.md`).

[badge-forks]: https://img.shields.io/github/forks/demaconsulting/SysML2Workbench?style=plastic
[badge-stars]: https://img.shields.io/github/stars/demaconsulting/SysML2Workbench?style=plastic
[badge-contributors]: https://img.shields.io/github/contributors/demaconsulting/SysML2Workbench?style=plastic
[badge-license]: https://img.shields.io/github/license/demaconsulting/SysML2Workbench?style=plastic
[badge-build]: https://img.shields.io/github/actions/workflow/status/demaconsulting/SysML2Workbench/build_on_push.yaml?style=plastic
[badge-quality]: https://sonarcloud.io/api/project_badges/measure?project=demaconsulting_SysML2Workbench&metric=alert_status
[badge-security]: https://sonarcloud.io/api/project_badges/measure?project=demaconsulting_SysML2Workbench&metric=security_rating
[badge-release]: https://img.shields.io/github/v/release/demaconsulting/SysML2Workbench?style=plastic

[link-forks]: https://github.com/demaconsulting/SysML2Workbench/network/members
[link-stars]: https://github.com/demaconsulting/SysML2Workbench/stargazers
[link-contributors]: https://github.com/demaconsulting/SysML2Workbench/graphs/contributors
[link-license]: https://github.com/demaconsulting/SysML2Workbench/blob/main/LICENSE
[link-build]: https://github.com/demaconsulting/SysML2Workbench/actions/workflows/build_on_push.yaml
[link-quality]: https://sonarcloud.io/dashboard?id=demaconsulting_SysML2Workbench
[link-security]: https://sonarcloud.io/dashboard?id=demaconsulting_SysML2Workbench
[link-release]: https://github.com/demaconsulting/SysML2Workbench/releases/latest

[hero]: https://raw.githubusercontent.com/demaconsulting/SysML2Workbench/main/docs/images/hero.png
