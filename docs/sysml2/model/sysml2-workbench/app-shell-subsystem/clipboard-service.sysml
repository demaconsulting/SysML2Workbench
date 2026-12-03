package SysML2Workbench_ClipboardService {
    private import SoftwareItemMetadata::*;

    part def ClipboardService {
        doc /* Clipboard abstraction (IClipboardService) and its Avalonia implementation, which writes text to the clipboard of the window hosting an anchor control on the UI thread and logs, rather than throws, when no clipboard is reachable. */

        metadata info : SoftwareInfo {
            sourceFiles = ("src/DemaConsulting.SysML2Workbench/AppShellSubsystem/IClipboardService.cs", "src/DemaConsulting.SysML2Workbench/AppShellSubsystem/AvaloniaClipboardService.cs");
            testFiles = ("test/DemaConsulting.SysML2Workbench.UiTests/AppShellSubsystem/ClipboardServiceUiTests.cs");
            designFiles = ("docs/design/sysml2-workbench/app-shell-subsystem/clipboard-service.md");
            verificationFiles = ("docs/verification/sysml2-workbench/app-shell-subsystem/clipboard-service.md");
            requirementFiles = ("docs/reqstream/sysml2-workbench/app-shell-subsystem/clipboard-service.yaml");
        }
    }

    // ClipboardService writes through the TopLevel clipboard on the Avalonia UI thread
    dependency ClipboardService to OtsDependencies::Avalonia;
}