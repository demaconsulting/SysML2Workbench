package SysML2Workbench_SysmlSnippetGenerator {
    private import SoftwareItemMetadata::*;

    part def SysmlSnippetGenerator {
        doc /* Generates copy-pasteable SysML view syntax from GUI selections. */

        metadata info : SoftwareInfo {
            sourceFiles = ("src/DemaConsulting.SysML2Workbench/ViewBuilderSubsystem/SysmlSnippetGenerator.cs");
            testFiles = ("test/DemaConsulting.SysML2Workbench.Tests/ViewBuilderSubsystem/SysmlSnippetGeneratorTests.cs");
            designFiles = ("docs/design/sysml2-workbench/view-builder-subsystem/sysml-snippet-generator.md");
            verificationFiles = ("docs/verification/sysml2-workbench/view-builder-subsystem/sysml-snippet-generator.md");
            requirementFiles = ("docs/reqstream/sysml2-workbench/view-builder-subsystem/sysml-snippet-generator.yaml");
        }
    }

    // SysmlSnippetGenerator writes expose clauses from the SysML2Tools ExposeRecursionKind
    dependency SysmlSnippetGenerator to OtsDependencies::SysML2Tools;
}
