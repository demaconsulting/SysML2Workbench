package SysML2Workbench_WorkspaceSourceSet {
    private import SoftwareItemMetadata::*;

    part def WorkspaceSourceSet {
        doc /* Ordered file/folder source list; resolves to a merged, deduplicated file set with per-source attribution. */

        metadata info : SoftwareInfo {
            sourceFiles = ("src/DemaConsulting.SysML2Workbench/WorkspaceSubsystem/WorkspaceSourceSet.cs");
            testFiles = ("test/DemaConsulting.SysML2Workbench.Tests/WorkspaceSubsystem/WorkspaceSourceSetTests.cs");
            designFiles = ("docs/design/sysml2-workbench/workspace-subsystem/workspace-source-set.md");
            verificationFiles = ("docs/verification/sysml2-workbench/workspace-subsystem/workspace-source-set.md");
            requirementFiles = ("docs/reqstream/sysml2-workbench/workspace-subsystem/workspace-source-set.yaml");
        }
    }

    // WorkspaceSourceSet discovers model files with the SysML2Tools GlobFileCollector
    dependency WorkspaceSourceSet to OtsDependencies::SysML2Tools;
}
