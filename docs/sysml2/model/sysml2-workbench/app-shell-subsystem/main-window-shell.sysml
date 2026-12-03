package SysML2Workbench_MainWindowShell {
    private import SoftwareItemMetadata::*;

    part def MainWindowShell {
        doc /* Hosts the main window, navigation, and tabbed view shell. */

        metadata info : SoftwareInfo {
            sourceFiles = ("src/DemaConsulting.SysML2Workbench/AppShellSubsystem/MainWindowShell.cs");
            testFiles = ("test/DemaConsulting.SysML2Workbench.Tests/AppShellSubsystem/MainWindowShellTests.cs");
            designFiles = ("docs/design/sysml2-workbench/app-shell-subsystem/main-window-shell.md");
            verificationFiles = ("docs/verification/sysml2-workbench/app-shell-subsystem/main-window-shell.md");
            requirementFiles = ("docs/reqstream/sysml2-workbench/app-shell-subsystem/main-window-shell.yaml");
        }
    }

    // MainWindowShell hosts its views and controls in Avalonia
    dependency MainWindowShell to OtsDependencies::Avalonia;

    // MainWindowShell shows source text in the AvaloniaEdit text editor
    dependency MainWindowShell to OtsDependencies::AvaloniaEdit;

    // MainWindowShell derives its dockable view models from Dock
    dependency MainWindowShell to OtsDependencies::Dock;

    // MainWindowShell parses, resolves, or queries the model with SysML2Tools
    dependency MainWindowShell to OtsDependencies::SysML2Tools;
}
