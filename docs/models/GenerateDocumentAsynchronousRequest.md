# PDFGeneratorAPI.Client.Model.GenerateDocumentAsynchronousRequest

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Callback** | [**CallbackParam**](CallbackParam.md) |  | 
**Template** | [**TemplateParam**](TemplateParam.md) |  | [optional] 
**Format** | **FormatParam** |  | [optional] 
**Output** | **AsyncOutputParam** |  | [optional] 
**Name** | **string** | Generated document name (optional) | [optional] [default to ""]
**Testing** | **bool** | When set to true the generation is not counted as merge (monthly usage), but a large PREVIEW stamp is added. | [optional] [default to false]
**MakeAccessible** | **bool** | Enables semantic document tagging. When enabled, a separate Make Accessible action is executed, which consumes additional credits. PDF output only; not applied when &#x60;testing&#x60; is true. | [optional] [default to false]
**Eseal** | **bool** | Seals the generated PDF with a digital signature (PAdES B-T) that carries a trusted RFC 3161 timestamp and your organization&#39;s name, so anyone can verify that the document has not changed since it was generated. The seal is applied last, after Make Accessible. Available for PDF documents only, and skipped in preview mode (&#x60;testing&#x60;). When enabled, a separate Sign document action is executed, which consumes additional credits. Requires the Simple Electronic Signature feature in your pricing plan, turned on in Document settings. | [optional] [default to false]
**Print** | **bool** | When set to true, the PDF opens the print dialog when it is opened in a viewer. | [optional] [default to false]
**EmptyLabels** | **int** | Number of label positions to leave empty at the start of the first sheet. Only applies to label templates. | [optional] [default to 0]
**Attachments** | [**List&lt;AttachmentsParamInner&gt;**](AttachmentsParamInner.md) | Files embedded into the generated PDF as attachments. Only PDF and XML files are accepted. | [optional] 
**Metadata** | [**MetadataParam**](MetadataParam.md) |  | [optional] 
**DisplayMode** | [**DisplayModeParam**](DisplayModeParam.md) |  | [optional] 

[[Back to Model list]](../../README.md#documentation-for-models) [[Back to API list]](../../README.md#documentation-for-api-endpoints) [[Back to README]](../../README.md)

