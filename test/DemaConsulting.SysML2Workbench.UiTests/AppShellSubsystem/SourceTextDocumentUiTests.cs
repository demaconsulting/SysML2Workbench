using Avalonia.Headless.XUnit;
using DemaConsulting.SysML2Workbench.AppShellSubsystem;
using DemaConsulting.SysML2Workbench.DiagnosticsPanelSubsystem;
using DemaConsulting.SysML2Workbench.LayoutRenderingSubsystem;
using DemaConsulting.SysML2Workbench.LoggingSubsystem;
using DemaConsulting.SysML2Workbench.ViewBuilderSubsystem;
using DemaConsulting.SysML2Workbench.ViewCatalogSubsystem;
using DemaConsulting.SysML2Workbench.WorkspaceSubsystem;

namespace DemaConsulting.SysML2Workbench.UiTests.AppShellSubsystem;

/// <summary>
///     Local view/view-model interaction tests for <see cref="SourceTextDocumentView" />, the view of the
///     SourceTextDocument unit.
/// </summary>
public sealed class SourceTextDocumentUiTests : IDisposable
{
    private readonly string _tempRoot = Directory.CreateTempSubdirectory("sysml2workbench-ui-tests-source-").FullName;

    private readonly string _tempLogRoot = Directory.CreateTempSubdirectory("sysml2workbench-ui-tests-source-logs-").FullName;

    /// <inheritdoc />
    public void Dispose()
    {
        if (Directory.Exists(_tempRoot))
        {
            Directory.Delete(_tempRoot, recursive: true);
        }

        if (Directory.Exists(_tempLogRoot))
        {
            Directory.Delete(_tempLogRoot, recursive: true);
        }
    }

    /// <summary>
    ///     Validates that the view shows the opened file's text in a read-only editor that applies the SysML
    ///     syntax-highlighting definition.
    /// </summary>
    [AvaloniaFact]
    public async Task SourceTextDocumentView_OpenedFile_ShowsReadOnlySysmlHighlightedText()
    {
        // Arrange
        const string content = "package Sample {\n    part def Engine;\n}\n";
        var filePath = PathHelpers.SafePathCombine(_tempRoot, "Sample.sysml");
        await File.WriteAllTextAsync(filePath, content);
        using var shell = new MainWindowShell(
            new MainWindowShellDependencies(
            new WorkspaceModel(),
            new FileWatcher(TimeSpan.FromMilliseconds(1)),
            new DiagnosticsAggregator(),
            new ViewCatalogPresenter(),
            new LayoutInvoker(),
            new DiagnosticsListView(),
            new SysmlSnippetGenerator(),
            new RollingFileLogger(_tempLogRoot)));
        await shell.AddFileSourceAsync(filePath);
        var tab = shell.OpenSourceTextTab(filePath);
        var viewModel = new SourceTextDocumentViewModel(shell, tab.Id);

        // Act
        var view = new SourceTextDocumentView { DataContext = viewModel };

        // Assert
        Assert.Equal(content, view.SourceTextEditor.Text);
        Assert.True(view.SourceTextEditor.IsReadOnly);
        Assert.Equal("SysML", view.SourceTextEditor.SyntaxHighlighting?.Name);
    }
}
