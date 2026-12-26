
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Test mode. Creates a `test_mi_...` invoice record without creating a payment-processor invoice or charging the customer. The computed total can be read from the `total` field on Get Invoice (`GET /v1/installations/{integrationConfigurationId}/billing/invoices/{invoiceId}`) and is emitted as `invoiceTotal` in `marketplace.invoice.created` (identified by the `test_` prefix on `invoiceId`). Note: `externalId` uniqueness is still enforced in the same namespace as live invoices for the installation.
    /// </summary>
    public sealed partial class SubmitInvoiceRequestTest
    {
        /// <summary>
        /// When `true` (default), validation errors return HTTP 400 without creating a test invoice. When `false`, business-rule validation still runs and returns `validationErrors` in the HTTP 200 response while creating the test invoice; request schema errors, invalid `final: true`, and duplicate `externalId` values still return HTTP 400 without creating a record.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("validate")]
        public bool? Validate { get; set; }

        /// <summary>
        /// Optional simulated payment outcome webhook to emit after `marketplace.invoice.created` (delivering `marketplace.invoice.overdue` requires overdue webhooks to be enabled for the integration).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("result")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.SubmitInvoiceRequestTestResultJsonConverter))]
        public global::Vercel.SubmitInvoiceRequestTestResult? Result { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SubmitInvoiceRequestTest" /> class.
        /// </summary>
        /// <param name="validate">
        /// When `true` (default), validation errors return HTTP 400 without creating a test invoice. When `false`, business-rule validation still runs and returns `validationErrors` in the HTTP 200 response while creating the test invoice; request schema errors, invalid `final: true`, and duplicate `externalId` values still return HTTP 400 without creating a record.
        /// </param>
        /// <param name="result">
        /// Optional simulated payment outcome webhook to emit after `marketplace.invoice.created` (delivering `marketplace.invoice.overdue` requires overdue webhooks to be enabled for the integration).
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SubmitInvoiceRequestTest(
            bool? validate,
            global::Vercel.SubmitInvoiceRequestTestResult? result)
        {
            this.Validate = validate;
            this.Result = result;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SubmitInvoiceRequestTest" /> class.
        /// </summary>
        public SubmitInvoiceRequestTest()
        {
        }

    }
}