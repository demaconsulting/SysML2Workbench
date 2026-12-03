package SysML2Workbench_PredefinedViewsPanel {
    private import SoftwareItemMetadata::*;

    part def PredefinedViewsPanel {
        doc /* Dock tool panel listing the workspace's predefined views, refreshed when workspace sources change, that renders the selected view through MainWindowShell and reports a failed render as a status message. */

        metadata info : SoftwareInfo {
            sourceFiles = ("src/DemaConsulting.SysML2Workbench/AppShellSubsystem/PredefinedViewsToolViewModel.cs", "src/DemaConsulting.SysML2Workbench/AppShellSubsystem/PredefinedViewsToolView.axaml", "src/DemaConsulting.SysML2Workbench/AppShellSubsystem/PredefinedViewsToolView.axaml.cs");
            testFiles = ("test/DemaConsulting.SysML2Workbench.Tests/AppShellSubsystem/PredefinedViewsToolViewModelTests.cs");
            designFiles = ("docs/design/sysml2-workbench/app-shell-subsystem/predefined-views-panel.md");
            verificationFiles = ("docs/verification/sysml2-workbench/app-shell-subsystem/predefined-views-panel.md");
            requirementFiles = ("docs/reqstream/sysml2-workbench/app-shell-subsystem/predefined-views-panel.yaml");
        }
    }

    // PredefinedViewsPanel's view is an Avalonia UserControl
    dependency PredefinedViewsPanel to OtsDependencies::Avalonia;

    // PredefinedViewsPanel generates its observable properties and selection-change handler with CommunityToolkit.Mvvm
    dependency PredefinedViewsPanel to OtsDependencies::CommunityToolkitMvvm;

    // PredefinedViewsPanel is a Dock tool panel
    dependency PredefinedViewsPanel to OtsDependencies::Dock;
}