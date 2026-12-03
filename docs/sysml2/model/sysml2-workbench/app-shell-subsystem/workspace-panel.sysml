package SysML2Workbench_WorkspacePanel {
    private import SoftwareItemMetadata::*;

    part def WorkspacePanel {
        doc /* Dock tool panel presenting workspace sources as a tree, with Add File/Add Folder/Remove and drag-and-drop. */

        metadata info : SoftwareInfo {
            sourceFiles = ("src/DemaConsulting.SysML2Workbench/AppShellSubsystem/WorkspacePanelToolViewModel.cs", "src/DemaConsulting.SysML2Workbench/AppShellSubsystem/WorkspacePanelToolView.axaml", "src/DemaConsulting.SysML2Workbench/AppShellSubsystem/WorkspacePanelToolView.axaml.cs");
            testFiles = ("test/DemaConsulting.SysML2Workbench.Tests/AppShellSubsystem/WorkspacePanelToolViewModelTests.cs", "test/DemaConsulting.SysML2Workbench.UiTests/AppShellSubsystem/WorkspacePanelUiTests.cs");
            designFiles = ("docs/design/sysml2-workbench/app-shell-subsystem/workspace-panel.md");
            verificationFiles = ("docs/verification/sysml2-workbench/app-shell-subsystem/workspace-panel.md");
            requirementFiles = ("docs/reqstream/sysml2-workbench/app-shell-subsystem/workspace-panel.yaml");
        }
    }

    // WorkspacePanel's view is an Avalonia TreeView with storage pickers and drag-and-drop
    dependency WorkspacePanel to OtsDependencies::Avalonia;

    // WorkspacePanel generates its observable view-model properties with CommunityToolkit.Mvvm
    dependency WorkspacePanel to OtsDependencies::CommunityToolkitMvvm;

    // WorkspacePanel derives its dockable view models from Dock
    dependency WorkspacePanel to OtsDependencies::Dock;

    // WorkspacePanel labels its tree nodes with Material icons
    dependency WorkspacePanel to OtsDependencies::MaterialIcons;
}
