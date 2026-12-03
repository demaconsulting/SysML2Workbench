### SourceTextDocument

#### Verification Approach

Tests in `test/DemaConsulting.SysML2Workbench.Tests/AppShellSubsystem/SourceTextDocumentViewModelTests.cs` construct
`SourceTextDocumentViewModel` over a real `MainWindowShell` with a source-text tab for a temporary file. The test in
`test/DemaConsulting.SysML2Workbench.UiTests/AppShellSubsystem/SourceTextDocumentUiTests.cs` builds the real
`SourceTextDocumentView` for such a tab and inspects its AvaloniaEdit editor. The keyword rule derived from the lexer is
qualified by the AvaloniaEdit OTS tests.

#### Test Environment

The view-model tests run under the standard .NET test runner; the view test runs under `Avalonia.Headless.XUnit`.
Both use temporary workspace and log folders.

#### Acceptance Criteria

- All tests in `test/DemaConsulting.SysML2Workbench.Tests/AppShellSubsystem/SourceTextDocumentViewModelTests.cs` and
  `test/DemaConsulting.SysML2Workbench.UiTests/AppShellSubsystem/SourceTextDocumentUiTests.cs` that correspond to the
  scenarios below pass with zero failures.
- The scenarios cover every requirement in
  `docs/reqstream/sysml2-workbench/app-shell-subsystem/source-text-document.yaml`.
- Any regression in the covered normal, boundary, or error flows produces a failing xUnit assertion.

#### Test Scenarios

**Text_OpenedFile_MatchesFileContents**: The view model's text equals the file's contents.

**Title_OpenedFile_EqualsFileName**: The view model's title equals the file name.

**Text_DeletedFile_ProducesFriendlyErrorMessage_DoesNotThrow**: For a file deleted before the tab is shown, the view
model is built without an exception and its text is a readable error message (error path).

**SourceTextDocumentView_OpenedFile_ShowsReadOnlySysmlHighlightedText**: The view's editor shows the file's text, is
read-only, and uses the highlighting definition named `SysML`.
