## YamlLint

### Verification Approach

The quality-checks job runs `dotnet yamllint --validate --results artifacts/yamllint-self-validation.trx`, then runs
`lint.ps1 -All`, which lints every YAML file of the repository and fails on any problem. A passing pipeline run with
every named test passing is the evidence.

### Test Scenarios

**YamlLintTool_LintDetectsProblems**: confirms `YamlLint-Lint`.

**YamlLintTool_LintAcceptsCleanFile**: confirms `YamlLint-Lint`.

**YamlLintTool_LintHonorsConfiguration**: confirms `YamlLint-Lint`.

**YamlLintTool_FixRepairsProblems**: confirms `YamlLint-Fix`.
