
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Invoice items.
    /// </summary>
    public sealed partial class GetInvoiceResponseItem
    {
        /// <summary>
        /// Partner's billing plan ID.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("billingPlanId")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string BillingPlanId { get; set; }

        /// <summary>
        /// Additional item details.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("details")]
        public string? Details { get; set; }

        /// <summary>
        /// Start and end are only needed if different from the period's start/end. ISO 8601 timestamp.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("end")]
        public string? End { get; set; }

        /// <summary>
        /// Invoice item name.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        /// Item price as submitted by the partner (unrounded). A dollar-based decimal string.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("price")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Price { get; set; }

        /// <summary>
        /// Item quantity.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("quantity")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double Quantity { get; set; }

        /// <summary>
        /// Partner's resource ID. If not specified, indicates installation-wide item.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("resourceId")]
        public string? ResourceId { get; set; }

        /// <summary>
        /// Start and end are only needed if different from the period's start/end. ISO 8601 timestamp.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("start")]
        public string? Start { get; set; }

        /// <summary>
        /// Item total as submitted by the partner (unrounded). Use the top-level "total" field for Vercel's computed cent-rounded invoice total. A dollar-based decimal string.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("total")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Total { get; set; }

        /// <summary>
        /// Units for item's quantity.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("units")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Units { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetInvoiceResponseItem" /> class.
        /// </summary>
        /// <param name="billingPlanId">
        /// Partner's billing plan ID.
        /// </param>
        /// <param name="name">
        /// Invoice item name.
        /// </param>
        /// <param name="price">
        /// Item price as submitted by the partner (unrounded). A dollar-based decimal string.
        /// </param>
        /// <param name="quantity">
        /// Item quantity.
        /// </param>
        /// <param name="total">
        /// Item total as submitted by the partner (unrounded). Use the top-level "total" field for Vercel's computed cent-rounded invoice total. A dollar-based decimal string.
        /// </param>
        /// <param name="units">
        /// Units for item's quantity.
        /// </param>
        /// <param name="details">
        /// Additional item details.
        /// </param>
        /// <param name="end">
        /// Start and end are only needed if different from the period's start/end. ISO 8601 timestamp.
        /// </param>
        /// <param name="resourceId">
        /// Partner's resource ID. If not specified, indicates installation-wide item.
        /// </param>
        /// <param name="start">
        /// Start and end are only needed if different from the period's start/end. ISO 8601 timestamp.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetInvoiceResponseItem(
            string billingPlanId,
            string name,
            string price,
            double quantity,
            string total,
            string units,
            string? details,
            string? end,
            string? resourceId,
            string? start)
        {
            this.BillingPlanId = billingPlanId ?? throw new global::System.ArgumentNullException(nameof(billingPlanId));
            this.Details = details;
            this.End = end;
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.Price = price ?? throw new global::System.ArgumentNullException(nameof(price));
            this.Quantity = quantity;
            this.ResourceId = resourceId;
            this.Start = start;
            this.Total = total ?? throw new global::System.ArgumentNullException(nameof(total));
            this.Units = units ?? throw new global::System.ArgumentNullException(nameof(units));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetInvoiceResponseItem" /> class.
        /// </summary>
        public GetInvoiceResponseItem()
        {
        }

    }
}