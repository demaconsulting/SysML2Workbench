package SysML2Workbench_MainWindow {
    private import SoftwareItemMetadata::*;

    part def MainWindow {
        doc /* Avalonia main window: the File, View, Query, and Help menus, the Dock layout of panels and documents composed by WorkbenchDockFactory, the bottom status bar, file pickers and drag-and-drop, and the reconciliation of Dock documents with MainWindowShell's open tabs. */

        metadata info : SoftwareInfo {
            sourceFiles = ("src/DemaConsulting.SysML2Workbench/AppShellSubsystem/MainWindowView.axaml", "src/DemaConsulting.SysML2Workbench/AppShellSubsystem/MainWindowView.axaml.cs", "src/DemaConsulting.SysML2Workbench/AppShellSubsystem/WorkbenchDockFactory.cs");
            testFiles = ("test/DemaConsulting.SysML2Workbench.UiTests/AppShellSubsystem/MainWindowUiTests.cs");
            designFiles = ("docs/design/sysml2-workbench/app-shell-subsystem/main-window.md");
            verificationFiles = ("docs/verification/sysml2-workbench/app-shell-subsystem/main-window.md");
            requirementFiles = ("docs/reqstream/sysml2-workbench/app-shell-subsystem/main-window.yaml");
        }
    }

    // MainWindow is an Avalonia window with menus, a status bar, storage pickers, and drag-and-drop
    dependency MainWindow to OtsDependencies::Avalonia;

    // MainWindow composes and hosts its panel and document layout with Dock
    dependency MainWindow to OtsDependencies::Dock;

    // MainWindow labels its menu items with Material icons
    dependency MainWindow to OtsDependencies::MaterialIcons;
}