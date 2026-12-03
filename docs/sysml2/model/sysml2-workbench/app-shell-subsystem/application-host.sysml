package SysML2Workbench_ApplicationHost {
    private import SoftwareItemMetadata::*;

    part def ApplicationHost {
        doc /* Starts and hosts the desktop application: the desktop entry point and Windows installer, the Avalonia application that composes MainWindowShell with its services and opens the main window, the application styles, the view-model-to-view lookup, the UI-thread dispatcher, the design-time shell, and the shared path-confinement helper. */

        metadata info : SoftwareInfo {
            sourceFiles = ("src/DemaConsulting.SysML2Workbench/App.axaml", "src/DemaConsulting.SysML2Workbench/App.axaml.cs", "src/DemaConsulting.SysML2Workbench/PathHelpers.cs", "src/DemaConsulting.SysML2Workbench/DemaConsulting.SysML2Workbench.csproj", "src/DemaConsulting.SysML2Workbench/AppShellSubsystem/ViewLocator.cs", "src/DemaConsulting.SysML2Workbench/AppShellSubsystem/AvaloniaUiDispatcher.cs", "src/DemaConsulting.SysML2Workbench/AppShellSubsystem/DesignTimeShellFactory.cs", "src/DemaConsulting.SysML2Workbench.Desktop/Program.cs", "src/DemaConsulting.SysML2Workbench.Desktop/app.manifest", "src/DemaConsulting.SysML2Workbench.Desktop/DemaConsulting.SysML2Workbench.Desktop.csproj", "src/DemaConsulting.SysML2Workbench.Installer/Package.wxs", "src/DemaConsulting.SysML2Workbench.Installer/DemaConsulting.SysML2Workbench.Installer.wixproj");
            testFiles = ("test/DemaConsulting.SysML2Workbench.Tests/AppShellSubsystem/ApplicationHostTests.cs", "test/DemaConsulting.SysML2Workbench.UiTests/AppShellSubsystem/ApplicationHostUiTests.cs");
            designFiles = ("docs/design/sysml2-workbench/app-shell-subsystem/application-host.md");
            verificationFiles = ("docs/verification/sysml2-workbench/app-shell-subsystem/application-host.md");
            requirementFiles = ("docs/reqstream/sysml2-workbench/app-shell-subsystem/application-host.yaml");
        }
    }

    // ApplicationHost starts the Avalonia desktop lifetime, styles, view lookup, and UI-thread dispatcher
    dependency ApplicationHost to OtsDependencies::Avalonia;

    // ApplicationHost applies the AvaloniaEdit control theme the source-text editor needs
    dependency ApplicationHost to OtsDependencies::AvaloniaEdit;

    // ApplicationHost applies the Dock Fluent theme the dock layout needs
    dependency ApplicationHost to OtsDependencies::Dock;

    // ApplicationHost applies the Material icon styles the menus and panels need
    dependency ApplicationHost to OtsDependencies::MaterialIcons;
}