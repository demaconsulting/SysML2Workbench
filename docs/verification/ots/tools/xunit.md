## XUnit

### Verification Approach

xUnit v3 is a test framework that never ships and has no self-validation mode, so it is verified by the CI
test run itself. Each scenario names a real repository test (unit, headless UI, and OTS integration tiers) that
xUnit must discover, execute, and record in a TRX result file. A passing pipeline run for all scenarios is the
evidence that both requirements are satisfied.

### Test Scenarios

#### ExportDefinition_EmitsSysmlViewSnippet

**Scenario**: xUnit discovers and runs this repository test as part of the CI test run.

**Expected**: xUnit executes the test, the test passes, and the result appears in the TRX output.

**Requirement coverage**: `XUnit-ExecuteAutomatedVerification`, `XUnit-ProvideTraceableTestEvidence`.

#### ElementTypeLabeler_GetTypeLabel_DefinitionNode_ReturnsDefinitionKeyword

**Scenario**: xUnit discovers and runs this repository test as part of the CI test run.

**Expected**: xUnit executes the test, the test passes, and the result appears in the TRX output.

**Requirement coverage**: `XUnit-ExecuteAutomatedVerification`, `XUnit-ProvideTraceableTestEvidence`.

#### LogEvent_WritesTimestampedEntry

**Scenario**: xUnit discovers and runs this repository test as part of the CI test run.

**Expected**: xUnit executes the test, the test passes, and the result appears in the TRX output.

**Requirement coverage**: `XUnit-ExecuteAutomatedVerification`, `XUnit-ProvideTraceableTestEvidence`.

#### WorkspacePanelToolView_Startup_EmptyWorkspace_ShowsEmptyState

**Scenario**: xUnit discovers and runs this repository test as part of the CI test run.

**Expected**: xUnit executes the test, the test passes, and the result appears in the TRX output.

**Requirement coverage**: `XUnit-ExecuteAutomatedVerification`, `XUnit-ProvideTraceableTestEvidence`.

#### RenderLayout_ProducesSvgDocument

**Scenario**: xUnit discovers and runs this repository test as part of the CI test run.

**Expected**: xUnit executes the test, the test passes, and the result appears in the TRX output.

**Requirement coverage**: `XUnit-ExecuteAutomatedVerification`, `XUnit-ProvideTraceableTestEvidence`.
