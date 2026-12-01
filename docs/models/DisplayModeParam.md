# PDFGeneratorAPI.Client.Model.DisplayModeParam
How a PDF viewer opens the document (optional). Applies to PDF output. A value left out takes the default listed for it, as a document generated without `display_mode` does; `null` is the same as leaving `display_mode` out.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Zoom** | **string** | Initial zoom. Left out, it is &#x60;fullwidth&#x60;, not the value named &#x60;default&#x60;. * &#x60;fullpage&#x60; - Fits the whole page in the window * &#x60;fullwidth&#x60; - Fits the page width to the window * &#x60;real&#x60; - Actual size (100%) * &#x60;default&#x60; - Leaves the zoom to the viewer: the PDF gets no open action, which some e-invoice validators require. Send it to get that; a Factur-X e-invoice always gets it.  | [optional] [default to ZoomEnum.Fullwidth]
**Layout** | **string** | Page layout * &#x60;SinglePage&#x60; - One page at a time * &#x60;OneColumn&#x60; - Pages in one continuous column * &#x60;TwoColumnLeft&#x60; - Pages in two columns, odd-numbered pages on the left * &#x60;TwoColumnRight&#x60; - Pages in two columns, odd-numbered pages on the right  | [optional] [default to LayoutEnum.SinglePage]
**Mode** | **string** | Panel shown when the document opens * &#x60;UseNone&#x60; - No panel * &#x60;UseOutlines&#x60; - Document outline (bookmarks) * &#x60;UseThumbs&#x60; - Page thumbnails * &#x60;FullScreen&#x60; - Full-screen mode, without menu bar or window controls  | [optional] [default to ModeEnum.UseNone]

[[Back to Model list]](../../README.md#documentation-for-models) [[Back to API list]](../../README.md#documentation-for-api-endpoints) [[Back to README]](../../README.md)

