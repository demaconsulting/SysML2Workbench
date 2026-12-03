using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.Threading;
using Avalonia.VisualTree;
using DemaConsulting.SysML2Workbench.AppShellSubsystem;
using DemaConsulting.SysML2Workbench.DiagnosticsPanelSubsystem;
using DemaConsulting.SysML2Workbench.LayoutRenderingSubsystem;
using DemaConsulting.SysML2Workbench.LoggingSubsystem;
using DemaConsulting.SysML2Workbench.ViewBuilderSubsystem;
using DemaConsulting.SysML2Workbench.ViewCatalogSubsystem;
using DemaConsulting.SysML2Workbench.WorkspaceSubsystem;
using Dock.Avalonia.Controls;
using Dock.Model.Controls;
using Dock.Model.Core;

namespace DemaConsulting.SysML2Workbench.UiTests.AppShellSubsystem;

/// <summary>
///     Local view/view-model interaction tests for <see cref="MainWindowView" />, running under Avalonia's
///     headless test platform (<see cref="AvaloniaFactAttribute" />). Unlike
///     <c>test/OtsSoftwareTests/AvaloniaTests.cs</c>, which qualifies the OTS Avalonia dependency itself against
///     its own requirements, these tests exercise this repository's own menu-command wiring and window
///     composition logic in-process, with no real window/Appium session involved.
/// </summary>
public sealed class MainWindowUiTests : IDisposable
{
    private readonly string _tempLogRoot = Directory.CreateTempSubdirectory("sysml2workbench-ui-tests-logs-").FullName;

    /// <inheritdoc />
    public void Dispose()
    {
        if (Directory.Exists(_tempLogRoot))
        {
            Directory.Delete(_tempLogRoot, recursive: true);
        }
    }

    private MainWindowShell CreateShell()
    {
        return new MainWindowShell(
            new MainWindowShellDependencies(
            new WorkspaceModel(),
            new FileWatcher(TimeSpan.FromMilliseconds(1)),
            new DiagnosticsAggregator(),
            new ViewCatalogPresenter(),
            new LayoutInvoker(),
            new DiagnosticsListView(),
            new SysmlSnippetGenerator(),
            new RollingFileLogger(_tempLogRoot)));
    }

    /// <summary>
    ///     Validates that the main window is constructed with the application's fixed title, since Appium's
    ///     Windows-path tests in <c>test/DemaConsulting.SysML2Workbench.IntegrationTests</c> rely on this exact
    ///     title to find and assert against the real launched window.
    /// </summary>
    [AvaloniaFact]
    public void MainWindowView_Startup_HasSysML2WorkbenchTitle()
    {
        // Arrange
        using var shell = CreateShell();

        // Act
        var window = new MainWindowView(shell);

        // Assert
        Assert.Equal("SysML2Workbench", window.Title);
    }

    /// <summary>
    ///     Validates that clicking the File menu's "Exit" item closes the main window, proving the click handler
    ///     wired in <c>MainWindowView.axaml.cs</c> (<c>OnExitMenuItemClick</c>) actually invokes
    ///     <see cref="Window.Close()" /> rather than merely being present in the XAML.
    /// </summary>
    [AvaloniaFact]
    public void MainWindowView_ExitMenuItem_Click_ClosesWindow()
    {
        // Arrange
        using var shell = CreateShell();
        var window = new MainWindowView(shell);
        window.Show();
        Dispatcher.UIThread.RunJobs();
        var exitMenuItem = window.FindControl<MenuItem>("ExitMenuItem");
        Assert.NotNull(exitMenuItem);

        var closed = false;
        window.Closed += (_, _) => closed = true;

        // Act
        exitMenuItem.RaiseEvent(new Avalonia.Interactivity.RoutedEventArgs(MenuItem.ClickEvent));
        Dispatcher.UIThread.RunJobs();

        // Assert
        Assert.True(closed);
    }

    /// <summary>
    ///     Validates that clicking the File menu's "Close All" item reaches
    ///     <see cref="MainWindowShell.CloseAllSourcesAsync" /> end-to-end - not just that the menu item exists
    ///     (which is only proved elsewhere by discoverability) - by pre-loading one file source before showing
    ///     the window, raising the item's <c>Click</c> event, pumping the dispatcher until the source set is empty
    ///     (the handler is <c>async void</c>), and asserting the shell's source set ends up empty.
    /// </summary>
    [AvaloniaFact]
    public async Task MainWindowView_CloseAllMenuItem_Click_ClosesAllSources()
    {
        // Arrange
        var tempRoot = Directory.CreateTempSubdirectory("sysml2workbench-ui-tests-").FullName;
        try
        {
            var filePath = PathHelpers.SafePathCombine(tempRoot, "Sample.sysml");
            await File.WriteAllTextAsync(filePath, "package Sample {\n    part def Widget;\n}\n");

            using var shell = CreateShell();
            await shell.AddFileSourceAsync(filePath);
            Assert.Single(shell.CurrentWorkspace.Sources);

            var window = new MainWindowView(shell);
            window.Show();
            Dispatcher.UIThread.RunJobs();
            var closeAllMenuItem = window.FindControl<MenuItem>("CloseAllMenuItem");
            Assert.NotNull(closeAllMenuItem);

            // Act
            closeAllMenuItem.RaiseEvent(new Avalonia.Interactivity.RoutedEventArgs(MenuItem.ClickEvent));

            // The click handler is async void, so pump the dispatcher until the observable outcome (an empty
            // source set) is reached; the token is only a generous safety net so a regression fails rather than
            // hangs, and is never the condition being verified.
            using var safetyNet = new CancellationTokenSource(TimeSpan.FromSeconds(30));
            while (shell.CurrentWorkspace.Sources.Count > 0 && !safetyNet.IsCancellationRequested)
            {
                Dispatcher.UIThread.RunJobs();
                await Task.Yield();
            }

            // Assert
            Assert.Empty(shell.CurrentWorkspace.Sources);
        }
        finally
        {
            Directory.Delete(tempRoot, recursive: true);
        }
    }

    /// <summary>
    ///     Validates that the main window's bottom status bar exists, carries the automation id Appium and
    ///     headless UI tests locate it by, and renders the shell's idle summary when no document tab is open.
    /// </summary>
    [AvaloniaFact]
    public void MainWindowView_Startup_StatusBarShowsIdleSummary()
    {
        // Arrange
        using var shell = CreateShell();

        // Act
        var window = new MainWindowView(shell);
        window.Show();
        Dispatcher.UIThread.RunJobs();
        var statusBarText = window.FindControl<TextBlock>("StatusBarText");

        // Assert
        Assert.NotNull(statusBarText);
        Assert.Equal(shell.GetActiveTabStatusSummary(), statusBarText.Text);
        Assert.Equal("Ready", statusBarText.Text);
    }

    /// <summary>
    ///     Validates that selecting a read-only source-text document tab updates the status bar with that file's
    ///     name and full path, proving <c>MainWindowView.OnFocusedDockableChanged</c>'s source-text arm forwards
    ///     the newly selected tab to the shell rather than only its diagram arm doing so. Selection is driven the
    ///     way Dock itself drives a clicked tab - <c>SetActiveDockable</c> followed by <c>SetFocusedDockable</c>,
    ///     which is exactly what Dock.Avalonia's internal <c>TryActivateDockable</c> does - so the assertion
    ///     covers the whole production chain from Dock's selection API through the window's focus-change handler
    ///     into the shell, matching the convention already used by <c>test/OtsSoftwareTests/AvaloniaTests.cs</c>.
    ///     The window is deliberately not shown: realizing Dock's document tab strip adds a two-way
    ///     <c>ActiveDockable</c> binding whose write-back races programmatic selection under load, which is a
    ///     property of the headless harness rather than of the behavior under test.
    /// </summary>
    [AvaloniaFact]
    public async Task MainWindowView_SourceTextDocumentTabSelected_StatusBarShowsFileSummary()
    {
        // Arrange: load a source that offers both a predefined view and a source-text document
        var tempRoot = Directory.CreateTempSubdirectory("sysml2workbench-ui-tests-").FullName;
        try
        {
            var filePath = PathHelpers.SafePathCombine(tempRoot, "Sample.sysml");
            await File.WriteAllTextAsync(
                filePath,
                "package Sample {\n"
                + "    part def Engine;\n"
                + "    view EngineView {\n"
                + "        expose Engine;\n"
                + "        render asGeneralDiagram;\n"
                + "    }\n"
                + "}\n");

            using var shell = CreateShell();
            await shell.AddFileSourceAsync(filePath);

            var window = new MainWindowView(shell);
            var statusBarText = window.FindControl<TextBlock>("StatusBarText");
            Assert.NotNull(statusBarText);

            shell.SelectPredefinedView(shell.ViewCatalog.AvailableViews[0].QualifiedName);
            shell.OpenSourceTextTab(filePath);

            var factory = (WorkbenchDockFactory)window.WorkbenchDockControl.Layout!.Factory!;
            var documents = factory.DiagramDock.VisibleDockables!;
            var diagramDocument = documents.OfType<DiagramDocumentViewModel>().Single();
            var sourceTextDocument = documents.OfType<SourceTextDocumentViewModel>().Single();

            // Act: select the diagram tab first, so selecting the source-text tab is a genuine transition
            SelectDocumentTab(factory, diagramDocument);
            Assert.Equal("Sample::EngineView", shell.ActiveTabId);
            Assert.Equal("General view \u2014 Engine", statusBarText.Text);

            SelectDocumentTab(factory, sourceTextDocument);

            // Assert
            Assert.Equal(filePath, shell.ActiveTabId);
            Assert.Equal($"Sample.sysml \u2014 {filePath}", statusBarText.Text);
        }
        finally
        {
            Directory.Delete(tempRoot, recursive: true);
        }
    }

    /// <summary>
    ///     Validates that the main window composes the workspace, predefined-views, and diagnostics panels and the
    ///     document area into its Dock layout, with the workspace panel leading the left sidebar and shown by
    ///     default, and with a document area that cannot collapse away.
    /// </summary>
    [AvaloniaFact]
    public void MainWindowView_Startup_ComposesPanelsAndDocumentAreaInDockLayout()
    {
        // Arrange
        using var shell = CreateShell();

        // Act
        var window = new MainWindowView(shell);
        window.Show();
        Dispatcher.UIThread.RunJobs();

        // Assert: every panel and the document area are part of the hosted layout
        var layout = window.WorkbenchDockControl.Layout;
        Assert.NotNull(layout);
        var factory = Assert.IsType<WorkbenchDockFactory>(layout.Factory);
        var dockables = CollectDockables(layout);
        var workspacePanel = Assert.Single(dockables.OfType<WorkspacePanelToolViewModel>());
        var predefinedViews = Assert.Single(dockables.OfType<PredefinedViewsToolViewModel>());
        Assert.Single(dockables.OfType<DiagnosticsToolViewModel>());
        Assert.Contains(factory.DiagramDock, dockables);
        Assert.False(factory.DiagramDock.IsCollapsable);

        // Assert: the workspace panel leads the sidebar and is the tab shown by default
        var sidebar = Assert.IsAssignableFrom<IToolDock>(workspacePanel.Owner);
        Assert.Same(workspacePanel, sidebar.VisibleDockables![0]);
        Assert.Same(predefinedViews, sidebar.VisibleDockables[1]);
        Assert.Same(workspacePanel, sidebar.ActiveDockable);

        window.Close();
    }

    /// <summary>
    ///     Validates that picking an open panel from the View menu closes it, and picking it again restores the
    ///     same panel instance to its original place in the layout.
    /// </summary>
    [AvaloniaFact]
    public void MainWindowView_ViewMenuPanelItem_Click_ClosesAndRestoresSamePanel()
    {
        // Arrange
        using var shell = CreateShell();
        var window = new MainWindowView(shell);
        window.Show();
        Dispatcher.UIThread.RunJobs();
        var layout = window.WorkbenchDockControl.Layout!;
        var diagnostics = Assert.Single(CollectDockables(layout).OfType<DiagnosticsToolViewModel>());
        var originalOwner = diagnostics.Owner;
        var diagnosticsMenuItem = window.FindControl<MenuItem>("DiagnosticsMenuItem");
        Assert.NotNull(diagnosticsMenuItem);

        // Act: close the panel from the View menu
        diagnosticsMenuItem.RaiseEvent(new Avalonia.Interactivity.RoutedEventArgs(MenuItem.ClickEvent));
        Dispatcher.UIThread.RunJobs();
        var isOpenAfterClose = diagnostics.IsOpen;
        var isInLayoutAfterClose = CollectDockables(layout).Contains(diagnostics);

        // Act: restore it from the View menu
        diagnosticsMenuItem.RaiseEvent(new Avalonia.Interactivity.RoutedEventArgs(MenuItem.ClickEvent));
        Dispatcher.UIThread.RunJobs();

        // Assert
        Assert.False(isOpenAfterClose);
        Assert.False(isInLayoutAfterClose);
        Assert.True(diagnostics.IsOpen);
        Assert.Contains(diagnostics, CollectDockables(layout));
        Assert.Same(originalOwner, diagnostics.Owner);

        window.Close();
    }

    /// <summary>
    ///     Validates that the main window adds a diagram document when the shell opens a tab and removes it when
    ///     the shell closes that tab, leaving the empty document area in the layout.
    /// </summary>
    [AvaloniaFact]
    public async Task MainWindowView_ShellTabsChanged_AddsAndRemovesDocuments()
    {
        // Arrange
        var tempRoot = Directory.CreateTempSubdirectory("sysml2workbench-ui-tests-").FullName;
        try
        {
            var filePath = await WriteSampleViewFileAsync(tempRoot);
            using var shell = CreateShell();
            await shell.AddFileSourceAsync(filePath);
            var window = new MainWindowView(shell);
            var layout = window.WorkbenchDockControl.Layout!;
            var factory = (WorkbenchDockFactory)layout.Factory!;

            // Act: the shell opens a diagram tab
            shell.SelectPredefinedView(shell.ViewCatalog.AvailableViews[0].QualifiedName);
            var document = Assert.Single(factory.DiagramDock.VisibleDockables!.OfType<DiagramDocumentViewModel>());
            var openedTabId = document.TabId;

            // Act: the shell closes it again
            shell.CloseDiagramTab(openedTabId);

            // Assert
            Assert.Equal("Sample::EngineView", openedTabId);
            Assert.Empty(factory.DiagramDock.VisibleDockables ?? []);
            Assert.Contains(factory.DiagramDock, CollectDockables(layout));
        }
        finally
        {
            Directory.Delete(tempRoot, recursive: true);
        }
    }

    /// <summary>
    ///     Validates that closing a diagram document in the Dock layout, as the tab's close button does, closes the
    ///     matching shell tab.
    /// </summary>
    [AvaloniaFact]
    public async Task MainWindowView_DocumentClosed_ClosesShellTab()
    {
        // Arrange
        var tempRoot = Directory.CreateTempSubdirectory("sysml2workbench-ui-tests-").FullName;
        try
        {
            var filePath = await WriteSampleViewFileAsync(tempRoot);
            using var shell = CreateShell();
            await shell.AddFileSourceAsync(filePath);
            var window = new MainWindowView(shell);
            var factory = (WorkbenchDockFactory)window.WorkbenchDockControl.Layout!.Factory!;
            shell.SelectPredefinedView(shell.ViewCatalog.AvailableViews[0].QualifiedName);
            var document = Assert.Single(factory.DiagramDock.VisibleDockables!.OfType<DiagramDocumentViewModel>());

            // Act
            factory.CloseDockable(document);

            // Assert
            Assert.Empty(shell.OpenTabs);
            Assert.Null(shell.ActiveTabId);
        }
        finally
        {
            Directory.Delete(tempRoot, recursive: true);
        }
    }

    /// <summary>
    ///     Writes a one-file workspace defining the <c>Sample::EngineView</c> predefined view.
    /// </summary>
    /// <param name="folder">Folder to write the file into.</param>
    /// <returns>The path of the written file.</returns>
    private static async Task<string> WriteSampleViewFileAsync(string folder)
    {
        var filePath = PathHelpers.SafePathCombine(folder, "Sample.sysml");
        await File.WriteAllTextAsync(
            filePath,
            "package Sample {\n"
            + "    part def Engine;\n"
            + "    view EngineView {\n"
            + "        expose Engine;\n"
            + "        render asGeneralDiagram;\n"
            + "    }\n"
            + "}\n");
        return filePath;
    }

    /// <summary>
    ///     Collects every dockable reachable through the visible dockables of a layout, including the docks
    ///     themselves.
    /// </summary>
    /// <param name="dock">The dock to start from.</param>
    /// <returns>The dock and all dockables visible beneath it.</returns>
    private static List<IDockable> CollectDockables(IDock dock)
    {
        var result = new List<IDockable> { dock };
        foreach (var dockable in dock.VisibleDockables ?? [])
        {
            if (dockable is IDock child)
            {
                result.AddRange(CollectDockables(child));
            }
            else
            {
                result.Add(dockable);
            }
        }

        return result;
    }

    /// <summary>
    ///     Selects a document tab through the same two Dock factory calls that Dock.Avalonia's internal
    ///     <c>TryActivateDockable</c> makes when a user clicks a tab, so tests exercise the production
    ///     focus-notification path rather than a shortcut around it.
    /// </summary>
    /// <param name="factory">The workbench dock factory owning the document.</param>
    /// <param name="document">The document to select.</param>
    private static void SelectDocumentTab(WorkbenchDockFactory factory, IDockable document)
    {
        factory.SetActiveDockable(document);
        factory.SetFocusedDockable(factory.DiagramDock, document);
    }
}
