# PDFGeneratorAPI.Client.Model.Font

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Id** | **string** | The value of a component&#39;s &#x60;fontFamily&#x60; for this font | 
**Name** | **string** | Font name, as the editor shows it | 
**Styles** | **List&lt;Font.StylesEnum&gt;** | The styles the font has glyphs of its own for. Text in another style is drawn with the regular glyphs. | 
**Blocks** | **Dictionary&lt;string, int&gt;** | The Unicode blocks the font has at least half of the characters of, with the share it has in percent. 100 means every character of the block. | 
**Parent** | **string** | The &#x60;id&#x60; of the font this one is grouped under, such as another weight of the same family | 

[[Back to Model list]](../../README.md#documentation-for-models) [[Back to API list]](../../README.md#documentation-for-api-endpoints) [[Back to README]](../../README.md)

