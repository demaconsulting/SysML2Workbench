## CanvasNet

### Verification Approach

The build-docs job runs `dotnet canvasnet --validate --results artifacts/canvasnet-self-validation.trx` before the first
document is compiled, exercising the tool's built-in self-validation suite and recording the results for ReqStream. The
job then runs `pwsh docs/images/render-hero.ps1 -Check`, which uses the render and compare features on the real hero
image: it draws `docs/images/hero.svg` again and compares it with the committed `hero.png`, failing the build when
they differ. A passing pipeline run with every named test passing is the evidence.

### Test Scenarios

**CanvasNetTool_RenderSvg**: confirms `CanvasNet-Render`; self-validation renders a drawing to SVG.

**CanvasNetTool_RenderPng**: confirms `CanvasNet-Render`; self-validation renders a drawing to PNG.

**CanvasNetTool_Compare**: confirms `CanvasNet-Render`; self-validation compares two images against thresholds.
