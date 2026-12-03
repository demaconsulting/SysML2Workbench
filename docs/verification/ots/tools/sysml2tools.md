## SysML2Tools

### Verification Approach

The build-docs job runs `dotnet sysml2tools --validate --results artifacts/sysml2tools-self-validation.trx`, renders the
views of the real model, and runs FileAssert, whose `SysML2Tools_DesignDiagramsSvg` test asserts that every view's SVG
exists and is well-formed XML. A passing pipeline run with every named test passing is the evidence.

### Test Scenarios

**SysML2Tools_LintSelfTest**: confirms `SysML2Tools-Lint`.

**SysML2Tools_RenderSvgSelfTest**: confirms `SysML2Tools-Render`.

**SysML2Tools_DesignDiagramsSvg**: confirms `SysML2Tools-Render`.
