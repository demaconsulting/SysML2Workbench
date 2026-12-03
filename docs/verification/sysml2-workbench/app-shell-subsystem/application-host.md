### ApplicationHost

#### Verification Approach

Tests in `test/DemaConsulting.SysML2Workbench.Tests/AppShellSubsystem/ApplicationHostTests.cs` call `PathHelpers`
directly. Tests in `test/DemaConsulting.SysML2Workbench.UiTests/AppShellSubsystem/ApplicationHostUiTests.cs` run inside
the UI test assembly's headless application, which `TestAppBuilder` builds from the real `App`, so the application
styles and data templates under test are the production ones; they host third-party controls in a window, call
`ViewLocator` with real view models, and post work to `AvaloniaUiDispatcher` from a background thread. Program startup,
shell composition in `OnFrameworkInitializationCompleted`, the test startup options, and the installer need a real
desktop lifetime; they are verified by the Appium tests of the system tier, which launch the published application, and
by the installer build in CI.

#### Test Environment

`ApplicationHostTests` run under the standard .NET test runner; `ApplicationHostUiTests` run under
`Avalonia.Headless.XUnit` with a temporary log folder.

#### Acceptance Criteria

- All tests in `test/DemaConsulting.SysML2Workbench.Tests/AppShellSubsystem/ApplicationHostTests.cs` and
  `test/DemaConsulting.SysML2Workbench.UiTests/AppShellSubsystem/ApplicationHostUiTests.cs` that correspond to the
  scenarios below pass with zero failures.
- The scenarios cover every requirement in `docs/reqstream/sysml2-workbench/app-shell-subsystem/application-host.yaml`.
- Any regression in the covered normal, boundary, or error flows produces a failing xUnit assertion.

#### Test Scenarios

**App_HostedControls_GetThemedTemplates**: A Fluent button, a Dock control, a Material icon, an AvaloniaEdit text
editor, and a data grid shown in a window each get a control template.

**ViewLocator_ViewModelWithMatchingView_BuildsThatView**: The application registers the view locator, which matches
a `DiagnosticsToolViewModel` and builds a `DiagnosticsToolView` for it.

**ViewLocator_ObjectWithoutView_ShowsNotFoundPlaceholder**: The locator matches neither a plain object nor `null`,
builds nothing for `null`, and builds a `Not Found: System.Object` text block for a plain object (boundary and
error paths).

**AvaloniaUiDispatcher_PostFromBackgroundThread_RunsActionOnUiThread**: An action posted from a thread-pool thread
runs on the UI thread.

**AvaloniaUiDispatcher_NullAction_ThrowsArgumentNullException**: Posting `null` throws `ArgumentNullException`
(error path).

**SafePathCombine_RelativeSegments_CombinesUnderBase**: Segments that stay under the base folder are joined onto it.

**SafePathCombine_EscapingSegment_ThrowsArgumentException**: A `..` segment that leaves the base folder throws
`ArgumentException` (error path).

**SafePathCombine_NullSegment_ThrowsArgumentNullException**: A `null` segment throws `ArgumentNullException`
(error path).
