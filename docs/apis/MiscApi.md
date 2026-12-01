# PDFGeneratorAPI.Client.Api.MiscApi

All URIs are relative to *https://us1.pdfgeneratorapi.com/api/v4*

| Method | HTTP request | Description |
|--------|--------------|-------------|
| [**GetStatus**](MiscApi.md#getstatus) | **GET** /status | Get Service Status |

<a id="getstatus"></a>
# **GetStatus**
> GetStatus200Response GetStatus ()

Get Service Status

Returns service status / health


### Parameters
This endpoint does not need any parameter.
### Return type

[**GetStatus200Response**](GetStatus200Response.md)

### Authorization

No authorization required

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Returns service status |  -  |
| **500** | At least one check failed |  -  |

[[Back to top]](#) [[Back to API list]](../../README.md#documentation-for-api-endpoints) [[Back to Model list]](../../README.md#documentation-for-models) [[Back to README]](../../README.md)

