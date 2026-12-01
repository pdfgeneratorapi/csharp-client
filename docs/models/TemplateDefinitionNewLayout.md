# PDFGeneratorAPI.Client.Model.TemplateDefinitionNewLayout
Defines template layout (e.g page format, margins). A layout needs a format, an orientation and margins with all four sides.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Format** | **string** | Defines template page size. For any other size, use custom with width and height. | 
**Orientation** | **string** | Page orientation | 
**Margins** | [**TemplateDefinitionNewLayoutMargins**](TemplateDefinitionNewLayoutMargins.md) |  | 
**Width** | **decimal** | Page width in units. Left out, it is the format&#39;s width; send it with a custom format. | [optional] 
**Height** | **decimal** | Page height in units. Left out, it is the format&#39;s height; send it with a custom format. | [optional] 
**Unit** | **string** | Measure unit | [optional] [default to UnitEnum.Cm]
**Rotation** | **int** | Page rotation in degrees | [optional] 
**RepeatLayout** | [**TemplateDefinitionNewLayoutRepeatLayout**](TemplateDefinitionNewLayoutRepeatLayout.md) |  | [optional] 
**EmptyLabels** | **int** | Specifies how many blank lables to add to sheet label. | [optional] [default to 0]

[[Back to Model list]](../../README.md#documentation-for-models) [[Back to API list]](../../README.md#documentation-for-api-endpoints) [[Back to README]](../../README.md)

