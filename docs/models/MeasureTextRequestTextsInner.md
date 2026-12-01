# PDFGeneratorAPI.Client.Model.MeasureTextRequestTextsInner

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Text** | **string** | The text, as it will be printed. | 
**Width** | **decimal** | The width of the text box, without padding or border, in &#x60;unit&#x60;. | 
**FontSize** | **int** | The font size in pixels, as a text component&#39;s &#x60;fontSize&#x60;. | 
**FontFamily** | **string** | A font &#x60;id&#x60; from &#x60;GET /fonts&#x60;. | [optional] [default to "opensans"]
**FontType** | **List&lt;MeasureTextRequestTextsInner.FontTypeEnum&gt;** | The font styles that change the text&#39;s width. | [optional] 
**LineHeight** | **decimal** | The line height relative to the font size, as a text component&#39;s &#x60;lineHeight&#x60;. | [optional] [default to 1.15M]
**LetterSpacing** | **decimal** | The space added between characters, in pixels, as a text component&#39;s &#x60;letterSpacing&#x60;; a negative value tightens them. The width, lines and height include it. | [optional] [default to 0M]

[[Back to Model list]](../../README.md#documentation-for-models) [[Back to API list]](../../README.md#documentation-for-api-endpoints) [[Back to README]](../../README.md)

