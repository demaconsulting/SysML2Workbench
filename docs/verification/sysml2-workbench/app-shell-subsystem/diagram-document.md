### DiagramDocument

#### Verification Approach

Tests in `test/DemaConsulting.SysML2Workbench.Tests/AppShellSubsystem/DiagramDocumentViewModelTests.cs` construct
`DiagramDocumentViewModel` over a real `MainWindowShell` with a rendered predefined view and replace the clipboard with
a fake `IClipboardService` that records the copied text, so the copy logic is verified without a window. Tests in
`test/DemaConsulting.SysML2Workbench.UiTests/AppShellSubsystem/DiagramDocumentUiTests.cs` host the real
`DiagramDocumentView` in a headless window over a real rendered tab and send it mouse-wheel and drag input through
Avalonia's headless input simulation. Opening the context menu and the real clipboard are qualified by the Avalonia OTS
tests.

#### Test Environment

The view-model tests run under the standard .NET test runner; the view tests run under `Avalonia.Headless.XUnit`.
Both use temporary workspace and log folders.

#### Acceptance Criteria

- All tests in `test/DemaConsulting.SysML2Workbench.Tests/AppShellSubsystem/DiagramDocumentViewModelTests.cs` and
  `test/DemaConsulting.SysML2Workbench.UiTests/AppShellSubsystem/DiagramDocumentUiTests.cs` that correspond to the
  scenarios below pass with zero failures.
- The scenarios cover every requirement in `docs/reqstream/sysml2-workbench/app-shell-subsystem/diagram-document.yaml`.
- Any regression in the covered normal, boundary, or error flows produces a failing xUnit assertion.

#### Test Scenarios

**DiagramDocumentView_RenderedTab_ShowsDiagramImage**: The view shows the tab's diagram as an SVG image and, when the
tab reports a new rendering, replaces it with a new image.

**DiagramDocumentView_MouseWheel_ZoomsDiagram**: One forward wheel step over the diagram raises the canvas zoom level
and scales the image by the same factor.

**DiagramDocumentView_LeftDrag_PansDiagram**: A left-button drag of (30, 20) moves the canvas viewport offset by
(30, 20) and translates the image by the same offset.

**CopyAsSysmlAsync_ExportableTab_CopiesSnippetToClipboard**: For a predefined-view tab, the copy command is enabled and
copies view text containing the view and its expose clause.

**CopyAsSysmlAsync_NonExportableTab_LeavesClipboardUntouched**: For an unrendered custom-preview tab, the copy command
is disabled and nothing is copied (boundary: no derivable definition).

**CopyAsSysmlAsync_NoClipboardServiceAssigned_DoesNotThrow**: Copying before a clipboard service is assigned completes
without an exception (error path).
