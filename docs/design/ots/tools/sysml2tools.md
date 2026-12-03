## SysML2Tools

### Purpose

SysML2Tools (`DemaConsulting.SysML2Tools.Tool`) lints the architecture model under `docs/sysml2/` and renders its views
into the design document. It is the command-line tool, distinct from the SysML2Tools libraries that ship as runtime OTS.

### Features Used

- **Lint**: `lint --strict-unresolved` reports syntax errors and unresolved references.
- **Render**: `render --format svg` writes one SVG per declared view to `docs/design/generated/`.
- **Query**: agents query the model through the `sysml2tools-query` skill (not used by CI).
- **Self-validation**: runs its built-in test suite and writes the results (`--validate --results`).

### Integration Pattern

SysML2Tools is installed as a `dotnet` tool from the tool manifest. `lint.ps1` lints the model in the CI merge gate. The
build-docs job runs the self-validation (`artifacts/sysml2tools-self-validation.trx`), renders the views, and FileAssert
then asserts that every view's SVG exists and is well-formed (`SysML2Tools_DesignDiagramsSvg`).
