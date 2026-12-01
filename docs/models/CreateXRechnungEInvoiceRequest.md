# PDFGeneratorAPI.Client.Model.CreateXRechnungEInvoiceRequest

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Data** | **Object** | JSON payload that represents the Peppol BIS Billing 3.0 UBL Invoice (https://docs.peppol.eu/poacc/billing/3.0/) Use the Get schema endpoint to see the detailed payload structure. The object has a single key, &#x60;ubl:Invoice&#x60;; any other key is rejected with 422. | 
**Type** | **string** | Syntax of the XRechnung invoice. &#x60;UBL&#x60;, the default, produces XRechnung UBL; &#x60;CII&#x60; produces XRechnung CII. | [optional] [default to TypeEnum.UBL]
**Output** | **string** | Response format. When the \&quot;file\&quot; option is used the API returns the file inline. | [optional] [default to OutputEnum.Base64]

[[Back to Model list]](../../README.md#documentation-for-models) [[Back to API list]](../../README.md#documentation-for-api-endpoints) [[Back to README]](../../README.md)

