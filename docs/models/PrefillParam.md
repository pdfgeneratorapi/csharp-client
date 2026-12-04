# PDFGeneratorAPI.Client.Model.PrefillParam
Viewer prefill data, encrypted into the viewer URL. Only applied when `output` is `viewer`.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**IdCode** | **string** |  | [optional] 
**FirstName** | **string** |  | [optional] 
**LastName** | **string** |  | [optional] 
**Email** | **string** |  | [optional] 
**SignatureId** | **string** |  | [optional] 
**Editable** | **bool** |  | [optional] [default to true]
**SignatureType** | **string** | How the document is signed: &#x60;draw&#x60;, the signer draws their signature; &#x60;simple-electronic-signature&#x60;, the signed document is sealed with a Simple Electronic Signature; &#x60;draw-simple-electronic-signature&#x60;, both. Null for the organization&#39;s signing settings. The two with a Simple Electronic Signature need it on the pricing plan; without it, the request is refused with a 422. | [optional] 

[[Back to Model list]](../../README.md#documentation-for-models) [[Back to API list]](../../README.md#documentation-for-api-endpoints) [[Back to README]](../../README.md)

