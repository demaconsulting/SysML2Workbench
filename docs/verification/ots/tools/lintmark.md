## LintMark

### Verification Approach

The quality-checks job runs `dotnet lintmark --validate --results artifacts/lintmark-self-validation.trx`, then runs
`lint.ps1 -All`, which lints every Markdown file of the repository and fails on any finding. A passing pipeline run with
every named test passing is the evidence.

### Test Scenarios

**LintMark_CleanFileNoFindings**: confirms `LintMark-Lint`.

**LintMark_ViolationsReported**: confirms `LintMark-Lint`.

**LintMark_ConfigurationHonored**: confirms `LintMark-Lint`.

**LintMark_FixRewritesToCanonicalForm**: confirms `LintMark-Fix`.
