#nullable enable

namespace Vercel
{
    public partial interface IMarketplaceClient
    {
        /// <summary>
        /// Invoice Actions<br/>
        /// This endpoint allows the partner to request a refund for an invoice to Vercel. The invoice is created using the [Submit Invoice API](#submit-invoice-api).&lt;br/&gt; &lt;br/&gt; We recommend identifying the invoice by the Vercel invoice ID returned when it was submitted, rather than by your own external invoice ID. The Vercel invoice ID keeps identifying the invoice if the installation changes later, for example when it is transferred to another team, while an external invoice ID can stop resolving.
        /// </summary>
        /// <param name="integrationConfigurationId"></param>
        /// <param name="invoiceId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Vercel.ApiException"></exception>
        global::System.Threading.Tasks.Task UpdateInvoiceAsync(
            string integrationConfigurationId,
            string invoiceId,

            global::Vercel.UpdateInvoiceRequest2 request,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Invoice Actions<br/>
        /// This endpoint allows the partner to request a refund for an invoice to Vercel. The invoice is created using the [Submit Invoice API](#submit-invoice-api).&lt;br/&gt; &lt;br/&gt; We recommend identifying the invoice by the Vercel invoice ID returned when it was submitted, rather than by your own external invoice ID. The Vercel invoice ID keeps identifying the invoice if the installation changes later, for example when it is transferred to another team, while an external invoice ID can stop resolving.
        /// </summary>
        /// <param name="integrationConfigurationId"></param>
        /// <param name="invoiceId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Vercel.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Vercel.AutoSDKHttpResponse> UpdateInvoiceAsResponseAsync(
            string integrationConfigurationId,
            string invoiceId,

            global::Vercel.UpdateInvoiceRequest2 request,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Invoice Actions<br/>
        /// This endpoint allows the partner to request a refund for an invoice to Vercel. The invoice is created using the [Submit Invoice API](#submit-invoice-api).&lt;br/&gt; &lt;br/&gt; We recommend identifying the invoice by the Vercel invoice ID returned when it was submitted, rather than by your own external invoice ID. The Vercel invoice ID keeps identifying the invoice if the installation changes later, for example when it is transferred to another team, while an external invoice ID can stop resolving.
        /// </summary>
        /// <param name="integrationConfigurationId"></param>
        /// <param name="invoiceId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task UpdateInvoiceAsync(
            string integrationConfigurationId,
            string invoiceId,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}