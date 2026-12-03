### DiagnosticsPanel

#### Verification Approach

Tests in `test/DemaConsulting.SysML2Workbench.Tests/AppShellSubsystem/DiagnosticsToolViewModelTests.cs` construct
`DiagnosticsToolViewModel` over a real `MainWindowShell` and add temporary clean or broken workspace folders through the
shell, so the refresh on `SourcesChanged` is exercised end to end. The view only binds the three properties and is
verified by code review.

#### Test Environment

Tests run under the standard .NET test runner with temporary workspace and log folders.

#### Acceptance Criteria

- All tests in `test/DemaConsulting.SysML2Workbench.Tests/AppShellSubsystem/DiagnosticsToolViewModelTests.cs` that
  correspond to the scenarios below pass with zero failures.
- The scenarios cover every requirement in `docs/reqstream/sysml2-workbench/app-shell-subsystem/diagnostics-panel.yaml`.
- Any regression in the covered normal, boundary, or error flows produces a failing xUnit assertion.

#### Test Scenarios

**Construction_EmptyWorkspace_ShowsEmptyWorkspaceMessage**: With no sources, the panel lists no diagnostics and shows
`No diagnostics - workspace is empty` (boundary: zero sources).

**SourcesChanged_CleanWorkspace_ShowsNoIssuesMessage**: After a clean folder is added, the panel lists no diagnostics
and shows `No issues found`.

**SourcesChanged_WorkspaceWithErrors_ListsDiagnostics**: After a folder with a syntax error is added, the panel lists
the shell's visible diagnostics and shows no empty-state message.
