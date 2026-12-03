package SysML2Workbench_AboutDialog {
    private import SoftwareItemMetadata::*;

    part def AboutDialog {
        doc /* Modal About dialog presenting the application's name, tagline, build-stamped version, copyright, and key OSS dependency list. */

        metadata info : SoftwareInfo {
            sourceFiles = ("src/DemaConsulting.SysML2Workbench/AppShellSubsystem/AboutDialogViewModel.cs", "src/DemaConsulting.SysML2Workbench/AppShellSubsystem/AboutDialogView.axaml", "src/DemaConsulting.SysML2Workbench/AppShellSubsystem/AboutDialogView.axaml.cs");
            testFiles = ("test/DemaConsulting.SysML2Workbench.Tests/AppShellSubsystem/AboutDialogViewModelTests.cs");
            designFiles = ("docs/design/sysml2-workbench/app-shell-subsystem/about-dialog.md");
            verificationFiles = ("docs/verification/sysml2-workbench/app-shell-subsystem/about-dialog.md");
            requirementFiles = ("docs/reqstream/sysml2-workbench/app-shell-subsystem/about-dialog.yaml");
        }
    }

    // AboutDialog's view is a modal Avalonia window
    dependency AboutDialog to OtsDependencies::Avalonia;
}
