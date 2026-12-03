package SysML2Workbench_DiagnosticsPanel {
    private import SoftwareItemMetadata::*;

    part def DiagnosticsPanel {
        doc /* Dock tool panel listing the workspace diagnostics, refreshed when workspace sources change, with distinct messages for an empty workspace and for a workspace without issues. */

        metadata info : SoftwareInfo {
            sourceFiles = ("src/DemaConsulting.SysML2Workbench/AppShellSubsystem/DiagnosticsToolViewModel.cs", "src/DemaConsulting.SysML2Workbench/AppShellSubsystem/DiagnosticsToolView.axaml", "src/DemaConsulting.SysML2Workbench/AppShellSubsystem/DiagnosticsToolView.axaml.cs");
            testFiles = ("test/DemaConsulting.SysML2Workbench.Tests/AppShellSubsystem/DiagnosticsToolViewModelTests.cs");
            designFiles = ("docs/design/sysml2-workbench/app-shell-subsystem/diagnostics-panel.md");
            verificationFiles = ("docs/verification/sysml2-workbench/app-shell-subsystem/diagnostics-panel.md");
            requirementFiles = ("docs/reqstream/sysml2-workbench/app-shell-subsystem/diagnostics-panel.yaml");
        }
    }

    // DiagnosticsPanel's view is an Avalonia UserControl
    dependency DiagnosticsPanel to OtsDependencies::Avalonia;

    // DiagnosticsPanel generates its observable view-model properties with CommunityToolkit.Mvvm
    dependency DiagnosticsPanel to OtsDependencies::CommunityToolkitMvvm;

    // DiagnosticsPanel is a Dock tool panel
    dependency DiagnosticsPanel to OtsDependencies::Dock;

    // DiagnosticsPanel lists SysML2Tools diagnostics
    dependency DiagnosticsPanel to OtsDependencies::SysML2Tools;
}