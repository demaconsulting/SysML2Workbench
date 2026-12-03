### MainWindow

#### Verification Approach

Tests in `test/DemaConsulting.SysML2Workbench.UiTests/AppShellSubsystem/MainWindowUiTests.cs` construct the real
`MainWindowView` over a real `MainWindowShell` composed of real units, under Avalonia's headless platform, and drive it
through its menu items, its `WorkbenchDockFactory`, and the shell's own commands. Nothing is mocked. The
storage-provider pickers and drag-and-drop handlers are not unit-tested: they only pass a picked or dropped path to the
same `AddFileSourceAsync`/`AddFolderSourceAsync` methods that `MainWindowShellTests` cover, so they are verified by code
review and by the Appium tests of the system tier. Opening the dialogs from the menus is covered by those Appium tests.

#### Test Environment

Tests run under the standard .NET test runner with `Avalonia.Headless.XUnit` (`[AvaloniaFact]`), using the
assembly's headless `App` from `TestAppBuilder`, with temporary workspace and log folders. The assembly runs its
tests one at a time because they share one headless UI thread.

#### Acceptance Criteria

- All tests in `test/DemaConsulting.SysML2Workbench.UiTests/AppShellSubsystem/MainWindowUiTests.cs` that correspond to
  the scenarios below pass with zero failures.
- The scenarios cover every requirement in `docs/reqstream/sysml2-workbench/app-shell-subsystem/main-window.yaml`.
- Any regression in the covered normal, boundary, or error flows produces a failing xUnit assertion.

#### Test Scenarios

**MainWindowView_Startup_ComposesPanelsAndDocumentAreaInDockLayout**: The window's Dock layout holds the workspace,
predefined-views, and diagnostics panels and the non-collapsible document area, with the workspace panel first and
active in the left sidebar ahead of the predefined-views panel.

**MainWindowView_ViewMenuPanelItem_Click_ClosesAndRestoresSamePanel**: Clicking the View menu's Diagnostics item
closes the open panel (no longer open, no longer in the layout); clicking it again restores the same instance to its
original dock.

**MainWindowView_ShellTabsChanged_AddsAndRemovesDocuments**: Selecting a predefined view in the shell adds one
diagram document for that tab; closing the tab in the shell removes it, leaving the empty document area in the
layout.

**MainWindowView_DocumentClosed_ClosesShellTab**: Closing the diagram document through the Dock factory closes the
shell tab, leaving no open tab and no active tab.

**MainWindowView_SourceTextDocumentTabSelected_StatusBarShowsFileSummary**: Selecting a diagram document and then a
source-text document the way Dock does reports each focus change to the shell and updates the status bar to the
summary of the focused document (boundary: a genuine transition between two document kinds).

**MainWindowView_Startup_StatusBarShowsIdleSummary**: With no document open, the status bar exists and shows the
shell's idle summary `Ready`.

**MainWindowView_CloseAllMenuItem_Click_ClosesAllSources**: Clicking File > Close All with one source open leaves the
workspace with no sources.

**MainWindowView_ExitMenuItem_Click_ClosesWindow**: Clicking File > Exit closes the window.

**MainWindowView_Startup_HasSysML2WorkbenchTitle**: The window carries the title `SysML2Workbench` that the Appium
tests find it by.
