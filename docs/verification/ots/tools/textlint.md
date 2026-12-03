## TextLint

### Verification Approach

The quality-checks job runs `dotnet textlint --validate --results artifacts/textlint-self-validation.trx`, then runs
`lint.ps1 -All`, which spell-checks the configured files and fails on any finding. A passing pipeline run with every
named test passing is the evidence.

### Test Scenarios

**TextLintTool_CheckCleanFile**: confirms `TextLint-SpellCheck`.

**TextLintTool_CheckMisspelling**: confirms `TextLint-SpellCheck`.

**TextLintTool_CheckSettingsFile**: confirms `TextLint-SpellCheck`.

**TextLintTool_CheckTechnicalTerms**: confirms `TextLint-SpellCheck`.
