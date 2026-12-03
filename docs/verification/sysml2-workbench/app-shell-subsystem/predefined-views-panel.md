### PredefinedViewsPanel

#### Verification Approach

Tests in `test/DemaConsulting.SysML2Workbench.Tests/AppShellSubsystem/PredefinedViewsToolViewModelTests.cs` construct
`PredefinedViewsToolViewModel` over a real `MainWindowShell` and a temporary workspace defining one predefined view, and
drive it through the shell and through its `SelectedView` property, as the list box binding does. The view only binds
the properties and is verified by code review.

#### Test Environment

Tests run under the standard .NET test runner with temporary workspace and log folders.

#### Acceptance Criteria

- All tests in `test/DemaConsulting.SysML2Workbench.Tests/AppShellSubsystem/PredefinedViewsToolViewModelTests.cs` that
  correspond to the scenarios below pass with zero failures.
- The scenarios cover every requirement in
  `docs/reqstream/sysml2-workbench/app-shell-subsystem/predefined-views-panel.yaml`.
- Any regression in the covered normal, boundary, or error flows produces a failing xUnit assertion.

#### Test Scenarios

**Construction_EmptyWorkspace_ReportsEmptyWorkspace**: With no sources, the panel lists no views, reports the
workspace as empty, and has no selection (boundary: zero sources).

**SourcesChanged_WorkspaceWithViews_ListsAvailableViews**: After a folder is added, the panel lists its one view and
has no selection.

**SelectedView_Set_RendersViewInActiveTab**: Selecting the view opens one shell tab for it, makes it active with a
loaded diagram, and leaves no status message.

**SelectedView_RenderFails_ReportsStatusMessage**: Selecting a view left over from a closed workspace does not throw;
it sets a `Failed to render` status message and opens no tab (error path).
