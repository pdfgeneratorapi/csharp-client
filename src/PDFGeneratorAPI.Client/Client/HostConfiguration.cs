/*
 * PDF Generator API
 *
 * # Introduction [PDF Generator API](https://pdfgeneratorapi.com) allows you easily generate transactional PDF documents and reduce the development and support costs by enabling your users to create and manage their document templates using a browser-based drag-and-drop document editor.  The PDF Generator API features a web API architecture, allowing you to code in the language of your choice. This API supports the JSON media type, and uses UTF-8 character encoding.  ## Base URL The base URL for all the API endpoints is `https://us1.pdfgeneratorapi.com/api/v4`  For example * `https://us1.pdfgeneratorapi.com/api/v4/templates` * `https://us1.pdfgeneratorapi.com/api/v4/workspaces` * `https://us1.pdfgeneratorapi.com/api/v4/templates/123123`  ## Editor PDF Generator API comes with a powerful drag & drop editor that allows to create any kind of document templates, from barcode labels to invoices, quotes and reports. You can find tutorials and videos from our [Support Portal](https://support.pdfgeneratorapi.com). * [Component specification](https://support.pdfgeneratorapi.com/en/category/components-1ffseaj/) * [Expression Language documentation](https://support.pdfgeneratorapi.com/en/category/expression-language-q203pa/) * [Frequently asked questions and answers](https://support.pdfgeneratorapi.com/en/category/qanda-1ov519d/)  ## Definitions  ### Organization Organization is a group of workspaces owned by your account.  ### Workspace Workspace contains templates. Each workspace has access to their own templates and organization default templates.  ### Master Workspace Master Workspace is the main/default workspace of your Organization. The Master Workspace identifier is the email you signed up with.  ### Default Template Default template is a template that is available for all workspaces by default. You can set the template access type under Page Setup. If template has \"Organization\" access then your users can use them from the \"New\" menu in the Editor.  ### Data Field Data Field is a placeholder for the specific data in your JSON data set. In this example JSON you can access the buyer name using Data Field `{paymentDetails::buyerName}`. The separator between depth levels is :: (two colons). When designing the template you don’t have to know every Data Field, our editor automatically extracts all the available fields from your data set and provides an easy way to insert them into the template. ``` {     \"documentNumber\": 1,     \"paymentDetails\": {         \"method\": \"Credit Card\",         \"buyerName\": \"John Smith\"     },     \"items\": [         {             \"id\": 1,             \"name\": \"Item one\"         }     ] } ```  ## Rate limiting Our API endpoints use IP-based rate limiting and allow you to make up to 2 requests per second and 60 requests per minute. If you make more requests, you will receive a response with HTTP code 429.  Response headers contain additional values:  | Header   | Description                    | |- -- -- -- -|- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -| | X-RateLimit-Limit    | Maximum requests per minute                   | | X-RateLimit-Remaining    | The requests remaining in the current minute               | | Retry-After     | How many seconds you need to wait until you are allowed to make requests |  *  *  *  *  *  # Libraries and SDKs ## Postman Collection We have created a [Postman Collection](https://www.postman.com/pdfgeneratorapi/workspace/pdf-generator-api-public-workspace/overview) so you can easily test all the API endpoints without developing and code.   ## Client Libraries All our Client Libraries are auto-generated using [OpenAPI Generator](https://openapi-generator.tech/) which uses the OpenAPI v3 specification to automatically generate a client library in specific programming language.  * [PHP Client](https://github.com/pdfgeneratorapi/php-client) * [Java Client](https://github.com/pdfgeneratorapi/java-client) * [Ruby Client](https://github.com/pdfgeneratorapi/ruby-client) * [Python Client](https://github.com/pdfgeneratorapi/python-client) * [Javascript Client](https://github.com/pdfgeneratorapi/javascript-client)  We have validated the generated libraries, but let us know if you find any anomalies in the client code.  ## Model Context Protocol (MCP) Server Integrate document generation directly into your AI agents and LLM applications using our official Model Context Protocol (MCP) Server.  The MCP server provides a standardized interface that allows AI assistants (like Claude Desktop and other MCP-compatible clients) to securely interact with the PDF Generator API. With it, your AI applications can automatically fetch workspaces, retrieve templates, merge data, and generate PDF documents on the fly.  [Get PDF Generator API MCP Server](https://github.com/pdfgeneratorapi/mcp-server) *  *  *  *  *   # Authentication The PDF Generator API uses __JSON Web Tokens (JWT)__ to authenticate all API requests. These tokens offer a method to establish secure server-to-server authentication by transferring a compact JSON object with a signed payload of your account’s API Key and Secret. When authenticating to the PDF Generator API, a JWT should be generated uniquely by a __server-side application__ and included as a __Bearer Token__ in the header of each request.   <SecurityDefinitions />  ## Accessing your API Key and Secret You can find your __API Key__ and __API Secret__ from the __Account Settings__ page after you login to PDF Generator API [here](https://pdfgeneratorapi.com/login).  ## Creating a JWT JSON Web Tokens are composed of three sections: a header, a payload (containing a claim set), and a signature. The header and payload are JSON objects, which are serialized to UTF-8 bytes, then encoded using base64url encoding.  The JWT's header, payload, and signature are concatenated with periods (.). As a result, a JWT typically takes the following form: ``` {Base64url encoded header}.{Base64url encoded payload}.{Base64url encoded signature} ```  We recommend and support libraries provided on [jwt.io](https://jwt.io/). While other libraries can create JWT, these recommended libraries are the most robust.  ### Header Property `alg` defines which signing algorithm is being used. PDF Generator API users HS256. Property `typ` defines the type of token and it is always JWT. ``` {   \"alg\": \"HS256\",   \"typ\": \"JWT\" } ```  ### Payload The second part of the token is the payload, which contains the claims  or the pieces of information being passed about the user and any metadata required. It is mandatory to specify the following claims: * issuer (`iss`): Your API key * subject (`sub`): Workspace identifier * expiration time (`exp`): Timestamp (unix epoch time) until the token is valid. It is highly recommended to set the exp timestamp for a short period, i.e. a matter of seconds. This way, if a token is intercepted or shared, the token will only be valid for a short period of time.  ``` {   \"iss\": \"ad54aaff89ffdfeff178bb8a8f359b29fcb20edb56250b9f584aa2cb0162ed4a\",   \"sub\": \"demo.example@actualreports.com\",   \"exp\": 1586112639 } ```  ### Payload for Partners Our partners can send their unique identifier (provided by us) in JWT's partner_id claim. If the `partner_id` value is specified in the JWT, the organization making the request is automatically connected to the partner account. * Partner ID (`partner_id`): Unique identifier provide by PDF Generator API team  ``` {   \"iss\": \"ad54aaff89ffdfeff178bb8a8f359b29fcb20edb56250b9f584aa2cb0162ed4a\",   \"sub\": \"demo.example@actualreports.com\",   \"partner_id\": \"my-partner-identifier\",   \"exp\": 1586112639 } ```  ### Signature To create the signature part you have to take the encoded header, the encoded payload, a secret, the algorithm specified in the header, and sign that. The signature is used to verify the message wasn't changed along the way, and, in the case of tokens signed with a private key, it can also verify that the sender of the JWT is who it says it is. ``` HMACSHA256(     base64UrlEncode(header) + \".\" +     base64UrlEncode(payload),     API_SECRET) ```  ### Putting all together The output is three Base64-URL strings separated by dots. The following shows a JWT that has the previous header and payload encoded, and it is signed with a secret. ``` eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJpc3MiOiJhZDU0YWFmZjg5ZmZkZmVmZjE3OGJiOGE4ZjM1OWIyOWZjYjIwZWRiNTYyNTBiOWY1ODRhYTJjYjAxNjJlZDRhIiwic3ViIjoiZGVtby5leGFtcGxlQGFjdHVhbHJlcG9ydHMuY29tIn0.SxO-H7UYYYsclS8RGWO1qf0z1cB1m73wF9FLl9RCc1Q  // Base64 encoded header: eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9 // Base64 encoded payload: eyJpc3MiOiJhZDU0YWFmZjg5ZmZkZmVmZjE3OGJiOGE4ZjM1OWIyOWZjYjIwZWRiNTYyNTBiOWY1ODRhYTJjYjAxNjJlZDRhIiwic3ViIjoiZGVtby5leGFtcGxlQGFjdHVhbHJlcG9ydHMuY29tIn0 // Signature: SxO-H7UYYYsclS8RGWO1qf0z1cB1m73wF9FLl9RCc1Q ```  ## Temporary JWTs You can create a temporary token in [Account Settings](https://pdfgeneratorapi.com/account/organization) page after you login to PDF Generator API. The generated token uses your email address as the subject (`sub`) value and is valid for __15 minutes__. You can also use [jwt.io](https://jwt.io/) to generate test tokens for your API calls. These test tokens should never be used in production applications. *  *  *  *  *  # Error codes  Every error response is a JSON object with a `message` string. Request validation failures (422) also include an `errors` object keyed by the field that failed.  ```json {   \"message\": \"The identifier field is required.\",   \"errors\": {     \"identifier\": [\"The identifier field is required.\"]   } } ```  | Code   | Description                    | |- -- -- -- -|- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -| | 400    | Bad Request                    | | 401    | Unauthorized                   | | 402    | Payment Required               | | 403    | Forbidden                      | | 404    | Not Found                      | | 405    | Method Not Allowed             | | 409    | Conflict                       | | 410    | Gone                           | | 422    | Unprocessable Entity           | | 429    | Too Many Requests              | | 500    | Internal Server Error          | | 503    | Service Unavailable            |  ## 401 Unauthorized | Description                                                                       | |- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- --| | Authentication failed: JWT Token missing.                                         | | Authentication failed: Malformed JWT Token.                                       | | Authentication failed: Expired JWT Token.                                         | | Authentication failed: Invalid workspace.                                         | | Authentication failed: Invalid organization.                                      | | Authentication failed: This application no longer has access to the workspace.   | | Authentication failed: The sub field is required. (also `iss` and `exp`)          |  ## 402 Payment Required | Description                                                                       | |- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- --| | Your account is suspended, please upgrade your account or contact support@pdfgeneratorapi.com. |  ## 403 Forbidden | Description                                                                       | |- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- --| | You don't have permission to access this content. Please get in touch with your organization administrator to update your access permissions. | | This application was not granted permission for this request.                    | | Deleting own user is not allowed.                                                 | | Deleting organization owner is not allowed.                                       |  ## 404 Not Found | Description                                                                       | |- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- --| | Entity not found.                                                                 | | Route not found.                                                                  | | Workspace doesn’t have access to read the template.                               |  ## 422 Unprocessable Entity | Description                                                                       | |- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- --| | Unable to parse JSON, please check formatting.                                    | | Template id should be a numeric value.                                            | | The per page must be at least 1. (with `errors.per_page`)                         |  ## 429 Too Many Requests | Description                                                                       | |- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- --| | Per-second rate limit exceeded. Please slow down your requests.                   | | Per-minute rate limit exceeded. Please try again in a minute.                     | | Global per-second rate limit exceeded. Please slow down your requests.            | | Global per-minute rate limit exceeded. Please try again in a minute.              |  *  *  *  *  * 
 *
 * The version of the OpenAPI document: 4.0.39
 * Contact: support@pdfgeneratorapi.com
 * Generated by: https://github.com/openapitools/openapi-generator.git
 */

#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Net.Http;
using Microsoft.Extensions.DependencyInjection;
using PDFGeneratorAPI.Client.Api;
using PDFGeneratorAPI.Client.Model;

namespace PDFGeneratorAPI.Client.Client
{
    /// <summary>
    /// Provides hosting configuration for PDFGeneratorAPI.Client
    /// </summary>
    public class HostConfiguration
    {
        private readonly IServiceCollection _services;
        private readonly JsonSerializerOptions _jsonOptions = new JsonSerializerOptions();

        internal bool HttpClientsAdded { get; private set; }

        /// <summary>
        /// Instantiates the class 
        /// </summary>
        /// <param name="services"></param>
        public HostConfiguration(IServiceCollection services)
        {
            _services = services;
            _jsonOptions.Converters.Add(new JsonStringEnumConverter());
            _jsonOptions.Converters.Add(new DateTimeJsonConverter());
            _jsonOptions.Converters.Add(new DateTimeNullableJsonConverter());
            _jsonOptions.Converters.Add(new DateOnlyJsonConverter());
            _jsonOptions.Converters.Add(new DateOnlyNullableJsonConverter());
            _jsonOptions.Converters.Add(new AccessibilityOptionJsonConverter());
            _jsonOptions.Converters.Add(new AccessibilityOptionNullableJsonConverter());
            _jsonOptions.Converters.Add(new AddWatermarkRequestJsonConverter());
            _jsonOptions.Converters.Add(new AsyncOutputParamJsonConverter());
            _jsonOptions.Converters.Add(new AsyncOutputParamNullableJsonConverter());
            _jsonOptions.Converters.Add(new AttachmentsParamInnerJsonConverter());
            _jsonOptions.Converters.Add(new CallbackParamJsonConverter());
            _jsonOptions.Converters.Add(new ConvertHTML2PDFRequestJsonConverter());
            _jsonOptions.Converters.Add(new ConvertPDF2ImageRequestJsonConverter());
            _jsonOptions.Converters.Add(new ConvertURL2PDFRequestJsonConverter());
            _jsonOptions.Converters.Add(new CopyTemplateRequestJsonConverter());
            _jsonOptions.Converters.Add(new CreateEInvoiceRequestJsonConverter());
            _jsonOptions.Converters.Add(new CreateFacturXEInvoiceRequestJsonConverter());
            _jsonOptions.Converters.Add(new CreateFacturXEInvoiceRequestTemplateJsonConverter());
            _jsonOptions.Converters.Add(new CreateFacturXEInvoiceRequestTemplateIdJsonConverter());
            _jsonOptions.Converters.Add(new CreateWorkspaceRequestJsonConverter());
            _jsonOptions.Converters.Add(new CreateXRechnungEInvoiceRequestJsonConverter());
            _jsonOptions.Converters.Add(new DisplayModeParamJsonConverter());
            _jsonOptions.Converters.Add(new DocumentJsonConverter());
            _jsonOptions.Converters.Add(new DocumentActionJsonConverter());
            _jsonOptions.Converters.Add(new DocumentSignatureJsonConverter());
            _jsonOptions.Converters.Add(new DocumentSignaturesJsonConverter());
            _jsonOptions.Converters.Add(new DocumentUserJsonConverter());
            _jsonOptions.Converters.Add(new DocumentVersionJsonConverter());
            _jsonOptions.Converters.Add(new EInvoiceTypeJsonConverter());
            _jsonOptions.Converters.Add(new EInvoiceTypeNullableJsonConverter());
            _jsonOptions.Converters.Add(new EncryptAndDecryptBase64JsonConverter());
            _jsonOptions.Converters.Add(new EncryptAndDecryptUrlJsonConverter());
            _jsonOptions.Converters.Add(new EncryptDocumentRequestJsonConverter());
            _jsonOptions.Converters.Add(new ErrorJsonConverter());
            _jsonOptions.Converters.Add(new ExtractFormFieldsRequestJsonConverter());
            _jsonOptions.Converters.Add(new FillFormFieldsRequestJsonConverter());
            _jsonOptions.Converters.Add(new FontJsonConverter());
            _jsonOptions.Converters.Add(new FormActionDownloadJsonConverter());
            _jsonOptions.Converters.Add(new FormActionSendJsonConverter());
            _jsonOptions.Converters.Add(new FormActionSendSendDocumentJsonConverter());
            _jsonOptions.Converters.Add(new FormActionSendSendDocumentHeadersInnerJsonConverter());
            _jsonOptions.Converters.Add(new FormActionSignJsonConverter());
            _jsonOptions.Converters.Add(new FormActionStoreJsonConverter());
            _jsonOptions.Converters.Add(new FormConfigurationJsonConverter());
            _jsonOptions.Converters.Add(new FormConfigurationImportJsonConverter());
            _jsonOptions.Converters.Add(new FormConfigurationNewJsonConverter());
            _jsonOptions.Converters.Add(new FormConfigurationNewActionsInnerJsonConverter());
            _jsonOptions.Converters.Add(new FormFieldJsonConverter());
            _jsonOptions.Converters.Add(new FormFieldOptionsJsonConverter());
            _jsonOptions.Converters.Add(new FormFieldSubRowsInnerJsonConverter());
            _jsonOptions.Converters.Add(new FormFieldsBase64JsonConverter());
            _jsonOptions.Converters.Add(new FormFieldsUrlJsonConverter());
            _jsonOptions.Converters.Add(new FormFillBase64JsonConverter());
            _jsonOptions.Converters.Add(new FormFillUrlJsonConverter());
            _jsonOptions.Converters.Add(new FormTableColumnJsonConverter());
            _jsonOptions.Converters.Add(new FormatParamJsonConverter());
            _jsonOptions.Converters.Add(new FormatParamNullableJsonConverter());
            _jsonOptions.Converters.Add(new GenerateDocumentAsynchronousRequestJsonConverter());
            _jsonOptions.Converters.Add(new GenerateDocumentBatchAsynchronousRequestJsonConverter());
            _jsonOptions.Converters.Add(new GenerateDocumentBatchRequestJsonConverter());
            _jsonOptions.Converters.Add(new GenerateDocumentRequestJsonConverter());
            _jsonOptions.Converters.Add(new GenerateQRCode200ResponseJsonConverter());
            _jsonOptions.Converters.Add(new GenerateQRCode200ResponseMetaJsonConverter());
            _jsonOptions.Converters.Add(new GenerateQRCodeRequestJsonConverter());
            _jsonOptions.Converters.Add(new GenerateViewerUrl200ResponseJsonConverter());
            _jsonOptions.Converters.Add(new GenerateViewerUrl200ResponseMetaJsonConverter());
            _jsonOptions.Converters.Add(new GenerateViewerUrlRequestJsonConverter());
            _jsonOptions.Converters.Add(new GetEInvoiceSchema200ResponseJsonConverter());
            _jsonOptions.Converters.Add(new GetFonts200ResponseJsonConverter());
            _jsonOptions.Converters.Add(new GetFormSchema200ResponseJsonConverter());
            _jsonOptions.Converters.Add(new GetStatus200ResponseJsonConverter());
            _jsonOptions.Converters.Add(new GetTemplateLibrary200ResponseJsonConverter());
            _jsonOptions.Converters.Add(new GetTemplateLibraryItems200ResponseJsonConverter());
            _jsonOptions.Converters.Add(new GetTemplateSchema200ResponseJsonConverter());
            _jsonOptions.Converters.Add(new ImportFormBase64JsonConverter());
            _jsonOptions.Converters.Add(new ImportFormRequestJsonConverter());
            _jsonOptions.Converters.Add(new ImportFormUrlJsonConverter());
            _jsonOptions.Converters.Add(new ImportTemplateBase64JsonConverter());
            _jsonOptions.Converters.Add(new ImportTemplateRequestJsonConverter());
            _jsonOptions.Converters.Add(new ImportTemplateUrlJsonConverter());
            _jsonOptions.Converters.Add(new ImportTemplateUrlTemplateJsonConverter());
            _jsonOptions.Converters.Add(new InlineObjectJsonConverter());
            _jsonOptions.Converters.Add(new InlineObject1JsonConverter());
            _jsonOptions.Converters.Add(new InlineObject10JsonConverter());
            _jsonOptions.Converters.Add(new InlineObject10MetaJsonConverter());
            _jsonOptions.Converters.Add(new InlineObject11JsonConverter());
            _jsonOptions.Converters.Add(new InlineObject11MetaJsonConverter());
            _jsonOptions.Converters.Add(new InlineObject11MetaStatsJsonConverter());
            _jsonOptions.Converters.Add(new InlineObject12JsonConverter());
            _jsonOptions.Converters.Add(new InlineObject12ResponseJsonConverter());
            _jsonOptions.Converters.Add(new InlineObject13JsonConverter());
            _jsonOptions.Converters.Add(new InlineObject13ResponseValueJsonConverter());
            _jsonOptions.Converters.Add(new InlineObject13ResponseValueDefaultJsonConverter());
            _jsonOptions.Converters.Add(new InlineObject13ResponseValueValueJsonConverter());
            _jsonOptions.Converters.Add(new InlineObject14JsonConverter());
            _jsonOptions.Converters.Add(new InlineObject15JsonConverter());
            _jsonOptions.Converters.Add(new InlineObject16JsonConverter());
            _jsonOptions.Converters.Add(new InlineObject17JsonConverter());
            _jsonOptions.Converters.Add(new InlineObject18JsonConverter());
            _jsonOptions.Converters.Add(new InlineObject19JsonConverter());
            _jsonOptions.Converters.Add(new InlineObject1ResponseJsonConverter());
            _jsonOptions.Converters.Add(new InlineObject2JsonConverter());
            _jsonOptions.Converters.Add(new InlineObject20JsonConverter());
            _jsonOptions.Converters.Add(new InlineObject20MetaJsonConverter());
            _jsonOptions.Converters.Add(new InlineObject21JsonConverter());
            _jsonOptions.Converters.Add(new InlineObject22JsonConverter());
            _jsonOptions.Converters.Add(new InlineObject22ResponseJsonConverter());
            _jsonOptions.Converters.Add(new InlineObject3JsonConverter());
            _jsonOptions.Converters.Add(new InlineObject4JsonConverter());
            _jsonOptions.Converters.Add(new InlineObject5JsonConverter());
            _jsonOptions.Converters.Add(new InlineObject6JsonConverter());
            _jsonOptions.Converters.Add(new InlineObject7JsonConverter());
            _jsonOptions.Converters.Add(new InlineObject8JsonConverter());
            _jsonOptions.Converters.Add(new InlineObject8MetaJsonConverter());
            _jsonOptions.Converters.Add(new InlineObject9JsonConverter());
            _jsonOptions.Converters.Add(new InlineObject9MetaJsonConverter());
            _jsonOptions.Converters.Add(new InlineObjectMetaJsonConverter());
            _jsonOptions.Converters.Add(new KeyFieldParamJsonConverter());
            _jsonOptions.Converters.Add(new KeyFieldParamNullableJsonConverter());
            _jsonOptions.Converters.Add(new MakeAccessibleBase64JsonConverter());
            _jsonOptions.Converters.Add(new MakeAccessibleRequestJsonConverter());
            _jsonOptions.Converters.Add(new MakeAccessibleUrlJsonConverter());
            _jsonOptions.Converters.Add(new MeasureText200ResponseJsonConverter());
            _jsonOptions.Converters.Add(new MeasureText200ResponseMetaJsonConverter());
            _jsonOptions.Converters.Add(new MeasureText200ResponseResponseInnerJsonConverter());
            _jsonOptions.Converters.Add(new MeasureTextRequestJsonConverter());
            _jsonOptions.Converters.Add(new MeasureTextRequestTextsInnerJsonConverter());
            _jsonOptions.Converters.Add(new MetadataParamJsonConverter());
            _jsonOptions.Converters.Add(new OpenEditorRequestJsonConverter());
            _jsonOptions.Converters.Add(new OpenEditorRequestDataJsonConverter());
            _jsonOptions.Converters.Add(new OptimizeBase64JsonConverter());
            _jsonOptions.Converters.Add(new OptimizeDocumentRequestJsonConverter());
            _jsonOptions.Converters.Add(new OptimizeUrlJsonConverter());
            _jsonOptions.Converters.Add(new OutputParamJsonConverter());
            _jsonOptions.Converters.Add(new OutputParamNullableJsonConverter());
            _jsonOptions.Converters.Add(new PaginationMetaJsonConverter());
            _jsonOptions.Converters.Add(new PrefillParamJsonConverter());
            _jsonOptions.Converters.Add(new PromoteTemplateVersion200ResponseJsonConverter());
            _jsonOptions.Converters.Add(new PublicTemplateLibraryItemJsonConverter());
            _jsonOptions.Converters.Add(new SignBase64JsonConverter());
            _jsonOptions.Converters.Add(new SignDocumentRequestJsonConverter());
            _jsonOptions.Converters.Add(new SignUrlJsonConverter());
            _jsonOptions.Converters.Add(new SignatureImageBase64JsonConverter());
            _jsonOptions.Converters.Add(new SignatureImageUrlJsonConverter());
            _jsonOptions.Converters.Add(new SignatureLocationParamJsonConverter());
            _jsonOptions.Converters.Add(new SignatureParamJsonConverter());
            _jsonOptions.Converters.Add(new SignatureValidationBase64JsonConverter());
            _jsonOptions.Converters.Add(new SignatureValidationUrlJsonConverter());
            _jsonOptions.Converters.Add(new SignerParamJsonConverter());
            _jsonOptions.Converters.Add(new StatusParamJsonConverter());
            _jsonOptions.Converters.Add(new StatusParamNullableJsonConverter());
            _jsonOptions.Converters.Add(new StoreDocumentRequestJsonConverter());
            _jsonOptions.Converters.Add(new TemplateJsonConverter());
            _jsonOptions.Converters.Add(new TemplateDefinitionJsonConverter());
            _jsonOptions.Converters.Add(new TemplateDefinitionNewJsonConverter());
            _jsonOptions.Converters.Add(new TemplateDefinitionNewDataSettingsJsonConverter());
            _jsonOptions.Converters.Add(new TemplateDefinitionNewEditorJsonConverter());
            _jsonOptions.Converters.Add(new TemplateDefinitionNewLayoutJsonConverter());
            _jsonOptions.Converters.Add(new TemplateDefinitionNewLayoutMarginsJsonConverter());
            _jsonOptions.Converters.Add(new TemplateDefinitionNewLayoutRepeatLayoutJsonConverter());
            _jsonOptions.Converters.Add(new TemplateDefinitionNewPagesInnerJsonConverter());
            _jsonOptions.Converters.Add(new TemplateDefinitionNewPagesInnerLayoutJsonConverter());
            _jsonOptions.Converters.Add(new TemplateDefinitionNewPagesInnerMarginsJsonConverter());
            _jsonOptions.Converters.Add(new TemplateDefinitionUpdateJsonConverter());
            _jsonOptions.Converters.Add(new TemplateParamJsonConverter());
            _jsonOptions.Converters.Add(new TemplateParamDataJsonConverter());
            _jsonOptions.Converters.Add(new TemplateVersionJsonConverter());
            _jsonOptions.Converters.Add(new TemplateVersionCollectionJsonConverter());
            _jsonOptions.Converters.Add(new TemplateVersionCollectionMetaJsonConverter());
            _jsonOptions.Converters.Add(new ValidatePdfSignaturesRequestJsonConverter());
            _jsonOptions.Converters.Add(new ValidationErrorJsonConverter());
            _jsonOptions.Converters.Add(new WatermarkBase64JsonConverter());
            _jsonOptions.Converters.Add(new WatermarkFileUrlJsonConverter());
            _jsonOptions.Converters.Add(new WatermarkFileUrlWatermarkJsonConverter());
            _jsonOptions.Converters.Add(new WatermarkImageJsonConverter());
            _jsonOptions.Converters.Add(new WatermarkImageContentBase64JsonConverter());
            _jsonOptions.Converters.Add(new WatermarkImageContentUrlJsonConverter());
            _jsonOptions.Converters.Add(new WatermarkPositionJsonConverter());
            _jsonOptions.Converters.Add(new WatermarkPositionNullableJsonConverter());
            _jsonOptions.Converters.Add(new WatermarkTextJsonConverter());
            _jsonOptions.Converters.Add(new WorkspaceJsonConverter());
            JsonSerializerOptionsProvider jsonSerializerOptionsProvider = new(_jsonOptions);
            _services.AddSingleton(jsonSerializerOptionsProvider);
            _services.AddSingleton<IApiFactory, ApiFactory>();
            _services.AddSingleton<AssetsApiEvents>();
            _services.AddSingleton<ConversionApiEvents>();
            _services.AddSingleton<DocumentsApiEvents>();
            _services.AddSingleton<EInvoicesApiEvents>();
            _services.AddSingleton<FontsApiEvents>();
            _services.AddSingleton<FormsApiEvents>();
            _services.AddSingleton<MiscApiEvents>();
            _services.AddSingleton<ServicesApiEvents>();
            _services.AddSingleton<TemplateLibraryApiEvents>();
            _services.AddSingleton<TemplateVersionsApiEvents>();
            _services.AddSingleton<TemplatesApiEvents>();
            _services.AddSingleton<WorkspacesApiEvents>();
        }

        /// <summary>
        /// Configures the HttpClients.
        /// </summary>
        /// <param name="client"></param>
        /// <param name="builder"></param>
        /// <returns></returns>
        public HostConfiguration AddApiHttpClients
        (
            Action<HttpClient>? client = null, Action<IHttpClientBuilder>? builder = null)
        {
            if (client == null)
                client = c => c.BaseAddress = new Uri(ClientUtils.BASE_ADDRESS);

            List<IHttpClientBuilder> builders = new List<IHttpClientBuilder>();

            builders.Add(_services.AddHttpClient<IAssetsApi, AssetsApi>(client));
            builders.Add(_services.AddHttpClient<IConversionApi, ConversionApi>(client));
            builders.Add(_services.AddHttpClient<IDocumentsApi, DocumentsApi>(client));
            builders.Add(_services.AddHttpClient<IEInvoicesApi, EInvoicesApi>(client));
            builders.Add(_services.AddHttpClient<IFontsApi, FontsApi>(client));
            builders.Add(_services.AddHttpClient<IFormsApi, FormsApi>(client));
            builders.Add(_services.AddHttpClient<IMiscApi, MiscApi>(client));
            builders.Add(_services.AddHttpClient<IServicesApi, ServicesApi>(client));
            builders.Add(_services.AddHttpClient<ITemplateLibraryApi, TemplateLibraryApi>(client));
            builders.Add(_services.AddHttpClient<ITemplateVersionsApi, TemplateVersionsApi>(client));
            builders.Add(_services.AddHttpClient<ITemplatesApi, TemplatesApi>(client));
            builders.Add(_services.AddHttpClient<IWorkspacesApi, WorkspacesApi>(client));
            
            if (builder != null)
                foreach (IHttpClientBuilder instance in builders)
                    builder(instance);

            HttpClientsAdded = true;

            return this;
        }

        /// <summary>
        /// Configures the JsonSerializerSettings
        /// </summary>
        /// <param name="options"></param>
        /// <returns></returns>
        public HostConfiguration ConfigureJsonOptions(Action<JsonSerializerOptions> options)
        {
            options(_jsonOptions);

            return this;
        }

        /// <summary>
        /// Adds tokens to your IServiceCollection
        /// </summary>
        /// <typeparam name="TTokenBase"></typeparam>
        /// <param name="token"></param>
        /// <returns></returns>
        public HostConfiguration AddTokens<TTokenBase>(TTokenBase token) where TTokenBase : TokenBase
        {
            return AddTokens(new TTokenBase[]{ token });
        }

        /// <summary>
        /// Adds tokens to your IServiceCollection
        /// </summary>
        /// <typeparam name="TTokenBase"></typeparam>
        /// <param name="tokens"></param>
        /// <returns></returns>
        public HostConfiguration AddTokens<TTokenBase>(IEnumerable<TTokenBase> tokens) where TTokenBase : TokenBase
        {
            TokenContainer<TTokenBase> container = new TokenContainer<TTokenBase>(tokens);
            _services.AddSingleton(services => container);

            return this;
        }

        /// <summary>
        /// Adds a token provider to your IServiceCollection
        /// </summary>
        /// <typeparam name="TTokenProvider"></typeparam>
        /// <typeparam name="TTokenBase"></typeparam>
        /// <returns></returns>
        public HostConfiguration UseProvider<TTokenProvider, TTokenBase>() 
            where TTokenProvider : TokenProvider<TTokenBase>
            where TTokenBase : TokenBase
        {
            _services.AddSingleton<TTokenProvider>();
            _services.AddSingleton<TokenProvider<TTokenBase>>(services => services.GetRequiredService<TTokenProvider>());

            return this;
        }
    }
}
