# PDFGeneratorAPI.Client.Model.SignerParam
The person the signature is recorded for. Leave it out, or send null, to sign as an unknown person.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**IdCode** | **string** | Signer&#39;s personal identification code | [optional] 
**FirstName** | **string** | Signer&#39;s first name | [optional] 
**LastName** | **string** | Signer&#39;s last name | [optional] 
**Email** | **string** | Signer&#39;s email address | [optional] 
**SignatureId** | **string** | Name of the signature field, without periods. If the document has an empty signature field with this name, the signature fills it, and a &#x60;signature&#x60; image goes in that field&#39;s box. The image&#39;s &#x60;location&#x60; is still required, because its &#x60;page&#x60; must exist in the document and it places the image when the document has no field with this name. A field that is already signed is rejected. Left out, a unique name is generated. | [optional] 

[[Back to Model list]](../../README.md#documentation-for-models) [[Back to API list]](../../README.md#documentation-for-api-endpoints) [[Back to README]](../../README.md)

