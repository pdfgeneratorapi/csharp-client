# PDFGeneratorAPI.Client.Model.TemplateDefinition
A template as stored. Its configuration fields are those a new template is sent with.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Name** | **string** | Template name | [optional] 
**Tags** | **List&lt;string&gt;** | A list of tags assigned to a template | [optional] 
**IsDraft** | **bool** | Indicates if the template is a draft or published. | [optional] 
**Layout** | [**TemplateDefinitionNewLayout**](TemplateDefinitionNewLayout.md) |  | [optional] 
**Pages** | [**List&lt;TemplateDefinitionNewPagesInner&gt;**](TemplateDefinitionNewPagesInner.md) | Defines page or label size, margins and components on page or label | [optional] 
**DataSettings** | [**TemplateDefinitionNewDataSettings**](TemplateDefinitionNewDataSettings.md) |  | [optional] 
**Editor** | [**TemplateDefinitionNewEditor**](TemplateDefinitionNewEditor.md) |  | [optional] 
**FontSubsetting** | **bool** | If font-subsetting is applied to document when generated | [optional] [default to false]
**BarcodeAsImage** | **bool** | Defines if barcodes are rendered as raster images instead of vector graphics. | [optional] [default to false]
**Id** | **int** | Unique identifier. &#x60;null&#x60; for a template library preview, which is not a template of the workspace. | [optional] 
**ImprovedHtmlSpacing** | **bool** | Measures HTML text the way it is drawn. New templates have it on; one saved before it existed keeps it off, and the layout it was designed with. | [optional] 
**BackgroundPdf** | **string** | A base64 PDF the pages are drawn on. Set when the template is imported from a PDF. | [optional] 

[[Back to Model list]](../../README.md#documentation-for-models) [[Back to API list]](../../README.md#documentation-for-api-endpoints) [[Back to README]](../../README.md)

