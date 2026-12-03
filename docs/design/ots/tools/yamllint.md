## YamlLint

### Purpose

YamlLint (`DemaConsulting.YamlLint.Tool`) lints and auto-fixes the YAML files of the repository (workflows,
requirements, review, and tool configuration). It reads `.yamllint.yaml` and runs on .NET, so the toolchain needs no
Python environment.

### Features Used

- **Lint**: `dotnet yamllint .` reports problems against the rules in `.yamllint.yaml`.
- **Fix**: `--fix` repairs fixable problems in place with LF line endings.
- **Self-validation**: runs its built-in test suite and writes the results (`--validate --results`).

### Integration Pattern

YamlLint is installed as a `dotnet` tool from the tool manifest. `lint.ps1` runs `dotnet yamllint .` in the CI merge
gate and fails on any problem; `fix.ps1` runs `--fix` locally. The `ignore` globs of `.yamllint.yaml` exclude vendored
and generated YAML. The quality-checks job runs the self-validation and stores `artifacts/yamllint-self-validation.trx`
as OTS evidence.
