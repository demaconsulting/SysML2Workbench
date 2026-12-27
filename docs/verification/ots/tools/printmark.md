## PrintMark

### Verification Approach

PrintMark is verified by evidence from the CI pipeline. After each collection is compiled to PDF with `--strict`, the
build-docs job runs FileAssert on the output; each `PrintMark_*Pdf` test asserts that the PDF exists, carries the
expected title, author, and subject metadata, has at least one page, and contains the expected document text. A passing
pipeline run with every named test passing is the evidence.

### Test Scenarios

**PrintMark_BuildNotesPdf**: confirms `PrintMark-PdfCompilation`; the Build Notes PDF includes the SBOM dependency
report ("Dependency Report" and "Shipped Components").

**PrintMark_CodeQualityPdf**: confirms `PrintMark-PdfCompilation`.

**PrintMark_ReviewPlanPdf**: confirms `PrintMark-PdfCompilation`.

**PrintMark_ReviewReportPdf**: confirms `PrintMark-PdfCompilation`.

**PrintMark_DesignPdf**: confirms `PrintMark-PdfCompilation`.

**PrintMark_VerificationPdf**: confirms `PrintMark-PdfCompilation`.

**PrintMark_UserGuidePdf**: confirms `PrintMark-PdfCompilation`.

**PrintMark_RequirementsPdf**: confirms `PrintMark-PdfCompilation`; compiled after the first ReqStream pass, so this
result is available to the final enforcement.

**PrintMark_TraceMatrixPdf**: confirms `PrintMark-PdfCompilation`; compiled after the first ReqStream pass, so this
result is available to the final enforcement.
