## CanvasNet

### Verification Approach

The build-docs job runs `dotnet canvasnet --validate --results artifacts/canvasnet-self-validation.trx` before the first
document is compiled. Every Pandoc step then runs the CanvasNet filter, and FileAssert checks each generated document. A
passing pipeline run with every named test passing is the evidence.

### Test Scenarios

**CanvasNetTool_PandocFilter**: confirms `CanvasNet-PandocFilter`.

**CanvasNetTool_RenderMermaid**: confirms `CanvasNet-PandocFilter`.

**CanvasNetTool_RenderSvg**: confirms `CanvasNet-PandocFilter`.
