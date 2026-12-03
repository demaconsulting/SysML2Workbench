## FileAssert

### Verification Approach

The build-docs job runs `dotnet fileassert --validate --results artifacts/fileassert-self-validation.trx` after the
documents are checked, exercising the built-in test suite and recording the results for ReqStream. A passing pipeline
run with every named test passing is the evidence.

### Test Scenarios

**FileAssert_VersionDisplay**: confirms `FileAssert-Operational`.

**FileAssert_HelpDisplay**: confirms `FileAssert-Operational`.

**FileAssert_File**: confirms `FileAssert-Validates`.

**FileAssert_Text**: confirms `FileAssert-Validates`.

**FileAssert_Html**: confirms `FileAssert-Validates`.

**FileAssert_Xml**: confirms `FileAssert-Validates`.

**FileAssert_Pdf**: confirms `FileAssert-Validates`.
