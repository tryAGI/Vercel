#nullable enable

namespace Vercel
{
    public partial interface IMarketplaceClient
    {
        /// <summary>
        /// Submit Invoice<br/>
        /// This endpoint allows the partner to submit an invoice to Vercel. The invoice is created in Vercel's billing system and sent to the customer. Depending on the type of billing plan, the invoice can be sent at a time of signup, at the start of the billing period, or at the end of the billing period.&lt;br/&gt; &lt;br/&gt; There are several limitations to the invoice submission:&lt;br/&gt; &lt;br/&gt; 1. A resource can only be billed once per the billing period and the billing plan.&lt;br/&gt; 2. The billing plan used to bill the resource must have been active for this resource during the billing period.&lt;br/&gt; 3. The billing plan used must be a subscription plan.&lt;br/&gt; 4. The interim usage data must be sent hourly for all types of subscriptions. See [Send subscription billing and usage data](#send-subscription-billing-and-usage-data) API on how to send interim billing and usage data.&lt;br/&gt; 5. If provided, `externalId` must be unique for the installation.&lt;br/&gt;
        /// </summary>
        /// <param name="integrationConfigurationId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Vercel.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Vercel.SubmitInvoiceResponse> SubmitInvoiceAsync(
            string integrationConfigurationId,

            global::Vercel.SubmitInvoiceRequest request,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Submit Invoice<br/>
        /// This endpoint allows the partner to submit an invoice to Vercel. The invoice is created in Vercel's billing system and sent to the customer. Depending on the type of billing plan, the invoice can be sent at a time of signup, at the start of the billing period, or at the end of the billing period.&lt;br/&gt; &lt;br/&gt; There are several limitations to the invoice submission:&lt;br/&gt; &lt;br/&gt; 1. A resource can only be billed once per the billing period and the billing plan.&lt;br/&gt; 2. The billing plan used to bill the resource must have been active for this resource during the billing period.&lt;br/&gt; 3. The billing plan used must be a subscription plan.&lt;br/&gt; 4. The interim usage data must be sent hourly for all types of subscriptions. See [Send subscription billing and usage data](#send-subscription-billing-and-usage-data) API on how to send interim billing and usage data.&lt;br/&gt; 5. If provided, `externalId` must be unique for the installation.&lt;br/&gt;
        /// </summary>
        /// <param name="integrationConfigurationId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Vercel.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Vercel.AutoSDKHttpResponse<global::Vercel.SubmitInvoiceResponse>> SubmitInvoiceAsResponseAsync(
            string integrationConfigurationId,

            global::Vercel.SubmitInvoiceRequest request,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Submit Invoice<br/>
        /// This endpoint allows the partner to submit an invoice to Vercel. The invoice is created in Vercel's billing system and sent to the customer. Depending on the type of billing plan, the invoice can be sent at a time of signup, at the start of the billing period, or at the end of the billing period.&lt;br/&gt; &lt;br/&gt; There are several limitations to the invoice submission:&lt;br/&gt; &lt;br/&gt; 1. A resource can only be billed once per the billing period and the billing plan.&lt;br/&gt; 2. The billing plan used to bill the resource must have been active for this resource during the billing period.&lt;br/&gt; 3. The billing plan used must be a subscription plan.&lt;br/&gt; 4. The interim usage data must be sent hourly for all types of subscriptions. See [Send subscription billing and usage data](#send-subscription-billing-and-usage-data) API on how to send interim billing and usage data.&lt;br/&gt; 5. If provided, `externalId` must be unique for the installation.&lt;br/&gt;
        /// </summary>
        /// <param name="integrationConfigurationId"></param>
        /// <param name="externalId">
        /// Partner-provided invoice identifier. If provided, it must be unique for this installation.
        /// </param>
        /// <param name="invoiceDate">
        /// Invoice date. Must be within the period's start and end.
        /// </param>
        /// <param name="memo">
        /// Additional memo for the invoice.
        /// </param>
        /// <param name="period">
        /// Subscription period for this billing cycle.
        /// </param>
        /// <param name="items"></param>
        /// <param name="discounts">
        /// Invoice discounts. Each discount amount is rounded independently to integer cents and applied as a separate negative line item. The sum of rounded discounts may not exceed the sum of rounded line items.
        /// </param>
        /// <param name="final">
        /// Set this to `true` if this is the final invoice for the installation. Can only be set when the installation is pending deletion.
        /// </param>
        /// <param name="test">
        /// Test mode. Creates a `test_mi_...` invoice record without creating a payment-processor invoice or charging the customer. The computed total can be read from the `total` field on Get Invoice (`GET /v1/installations/{integrationConfigurationId}/billing/invoices/{invoiceId}`) and is emitted as `invoiceTotal` in `marketplace.invoice.created` (identified by the `test_` prefix on `invoiceId`). Note: `externalId` uniqueness is still enforced in the same namespace as live invoices for the installation.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Vercel.SubmitInvoiceResponse> SubmitInvoiceAsync(
            string integrationConfigurationId,
            global::System.DateTime invoiceDate,
            global::Vercel.SubmitInvoiceRequestPeriod period,
            global::System.Collections.Generic.IList<global::Vercel.SubmitInvoiceRequestItem> items,
            string? externalId = default,
            string? memo = default,
            global::System.Collections.Generic.IList<global::Vercel.SubmitInvoiceRequestDiscount>? discounts = default,
            bool? final = default,
            global::Vercel.SubmitInvoiceRequestTest? test = default,
            global::Vercel.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}