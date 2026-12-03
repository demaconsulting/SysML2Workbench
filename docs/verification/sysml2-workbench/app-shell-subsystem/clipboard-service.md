### ClipboardService

#### Verification Approach

Tests in `test/DemaConsulting.SysML2Workbench.UiTests/AppShellSubsystem/ClipboardServiceUiTests.cs` use the real
`AvaloniaClipboardService` against the headless platform's real clipboard. A shown window provides a reachable
clipboard; a control that is in no window provides the unreachable case, with a real `RollingFileLogger` writing to a
temporary folder. View models that use the `IClipboardService` interface are tested with fakes in their own unit tests.

#### Test Environment

Tests run under `Avalonia.Headless.XUnit` with a temporary log folder.

#### Acceptance Criteria

- All tests in `test/DemaConsulting.SysML2Workbench.UiTests/AppShellSubsystem/ClipboardServiceUiTests.cs` that
  correspond to the scenarios below pass with zero failures.
- The scenarios cover every requirement in `docs/reqstream/sysml2-workbench/app-shell-subsystem/clipboard-service.yaml`.
- Any regression in the covered normal, boundary, or error flows produces a failing xUnit assertion.

#### Test Scenarios

**AvaloniaClipboardService_AnchorInShownWindow_PlacesTextOnClipboard**: Text copied through a service anchored to a
control in a shown window can be read back from that window's clipboard.

**AvaloniaClipboardService_DetachedAnchor_LogsErrorWithoutThrowing**: Copying through a service whose anchor is in no
window completes without an exception and writes an error entry to the log (error path).

**AvaloniaClipboardService_NullAnchor_ThrowsArgumentNullException**: Constructing the service without an anchor throws
`ArgumentNullException` (error path).
