# PDFGeneratorAPI.Client.Model.GenerateQRCodeRequest

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Content** | **string** | The content which is used to generate QR code | 
**Color** | **string** | QR code color as a hex color code | [optional] [default to "#000000"]
**LogoBase64** | **string** | A logo as a base64 image string (PNG, JPEG, WebP or AVIF) to add on the QR code. Cannot be combined with &#x60;logo_url&#x60;. | [optional] 
**LogoUrl** | **string** | Public HTTPS URL of a logo image (PNG, JPEG, WebP or AVIF) to add on the QR code. Cannot be combined with &#x60;logo_base64&#x60;. | [optional] 
**Output** | **string** | Response format | [optional] [default to OutputEnum.Base64]

[[Back to Model list]](../../README.md#documentation-for-models) [[Back to API list]](../../README.md#documentation-for-api-endpoints) [[Back to README]](../../README.md)

