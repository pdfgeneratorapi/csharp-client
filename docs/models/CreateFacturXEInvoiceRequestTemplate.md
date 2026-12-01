# PDFGeneratorAPI.Client.Model.CreateFacturXEInvoiceRequestTemplate
Template id, version id and data

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Id** | [**CreateFacturXEInvoiceRequestTemplateId**](CreateFacturXEInvoiceRequestTemplateId.md) |  | 
**Data** | **Object** | JSON payload that represents the Peppol BIS Billing 3.0 UBL Invoice (https://docs.peppol.eu/poacc/billing/3.0/) Use the Get schema endpoint to see the detailed payload structure. The object has a single key, &#x60;ubl:Invoice&#x60;; any other key is rejected with 422. The PDF is rendered from the same data, so the template can only use fields inside &#x60;ubl:Invoice&#x60;. | 
**VersionId** | **int** | Template version ID | [optional] 

[[Back to Model list]](../../README.md#documentation-for-models) [[Back to API list]](../../README.md#documentation-for-api-endpoints) [[Back to README]](../../README.md)

