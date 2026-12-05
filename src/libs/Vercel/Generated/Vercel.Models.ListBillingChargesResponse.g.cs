
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Extension of the base schema for Focus charges. Includes pricing information for all customers.
    /// </summary>
    public sealed partial class ListBillingChargesResponse
    {
        /// <summary>
        /// Charge amount serving as the basis for invoicing: the part of the charge not covered by commitment credits<br/>
        /// Example: 2.5F
        /// </summary>
        /// <example>2.5F</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("BilledCost")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double BilledCost { get; set; }

        /// <summary>
        /// The account that is invoiced: the organization ID for a team in an organization with Enterprise teams, otherwise the team ID.<br/>
        /// Example: team_nLlpyC6REAqxydlFKbrMDlud
        /// </summary>
        /// <example>team_nLlpyC6REAqxydlFKbrMDlud</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("BillingAccountId")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string BillingAccountId { get; set; }

        /// <summary>
        /// Name of the invoiced organization or team<br/>
        /// Example: Acme
        /// </summary>
        /// <example>Acme</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("BillingAccountName")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string BillingAccountName { get; set; }

        /// <summary>
        /// Currency used for billing (ISO 4217)<br/>
        /// Example: USD
        /// </summary>
        /// <example>USD</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("BillingCurrency")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.ListBillingChargesResponseBillingCurrencyJsonConverter))]
        public global::Vercel.ListBillingChargesResponseBillingCurrency BillingCurrency { get; set; }

        /// <summary>
        /// Exclusive end of the invoice period the charge falls in (ISO 8601 UTC)<br/>
        /// Example: 2025-02-01T08:00:00.000Z
        /// </summary>
        /// <example>2025-02-01T08:00:00.000Z</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("BillingPeriodEnd")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string BillingPeriodEnd { get; set; }

        /// <summary>
        /// Inclusive start of the invoice period the charge falls in (ISO 8601 UTC). Monthly periods stepped from the billed team's current billing period, or calendar months in America/Los_Angeles when it has none.<br/>
        /// Example: 2025-01-01T08:00:00.000Z
        /// </summary>
        /// <example>2025-01-01T08:00:00.000Z</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("BillingPeriodStart")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string BillingPeriodStart { get; set; }

        /// <summary>
        /// Classification of the charge. `Usage` for measured consumption; `Purchase` for flat-fee or licensed charges without a consumption unit.<br/>
        /// Example: Usage
        /// </summary>
        /// <example>Usage</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("ChargeCategory")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.ListBillingChargesResponseChargeCategoryJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vercel.ListBillingChargesResponseChargeCategory ChargeCategory { get; set; }

        /// <summary>
        /// `Correction` marks a row that corrects a previously invoiced billing period. No row does, so this is always null.<br/>
        /// Example: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        /// <example>openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("ChargeClass")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.ListBillingChargesResponseChargeClassJsonConverter))]
        public global::Vercel.ListBillingChargesResponseChargeClass? ChargeClass { get; set; }

        /// <summary>
        /// Short description of the charge. The service name.<br/>
        /// Example: Edge Requests
        /// </summary>
        /// <example>Edge Requests</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("ChargeDescription")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string ChargeDescription { get; set; }

        /// <summary>
        /// Exclusive end of the charge period (ISO 8601 UTC) - Required in v1.3<br/>
        /// Example: 2025-01-02T08:00:00.000Z
        /// </summary>
        /// <example>2025-01-02T08:00:00.000Z</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("ChargePeriodEnd")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string ChargePeriodEnd { get; set; }

        /// <summary>
        /// Inclusive start of the charge period (ISO 8601 UTC). Each period is one day starting at midnight in America/Los_Angeles, so 08:00 UTC in winter and 07:00 UTC in summer.<br/>
        /// Example: 2025-01-01T08:00:00.000Z
        /// </summary>
        /// <example>2025-01-01T08:00:00.000Z</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("ChargePeriodStart")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string ChargePeriodStart { get; set; }

        /// <summary>
        /// Volume of resource consumed. Null when ChargeCategory is not `Usage`; always paired with a non-null ConsumedUnit.<br/>
        /// Example: 6250000
        /// </summary>
        /// <example>6250000</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("ConsumedQuantity")]
        public double? ConsumedQuantity { get; set; }

        /// <summary>
        /// Unit of measurement for consumed quantity. Null when the charge is not measured in units.<br/>
        /// Example: Requests
        /// </summary>
        /// <example>Requests</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("ConsumedUnit")]
        public string? ConsumedUnit { get; set; }

        /// <summary>
        /// Cost of the charge at the contracted price, before commitment credits are applied. Equal to `EffectiveCost`.<br/>
        /// Example: 12.5F
        /// </summary>
        /// <example>12.5F</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("ContractedCost")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double ContractedCost { get; set; }

        /// <summary>
        /// Cost of the charge including the portion covered by commitment credits<br/>
        /// Example: 12.5F
        /// </summary>
        /// <example>12.5F</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("EffectiveCost")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double EffectiveCost { get; set; }

        /// <summary>
        /// Always `Vercel`<br/>
        /// Example: Vercel
        /// </summary>
        /// <example>Vercel</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("HostProviderName")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.ListBillingChargesResponseHostProviderNameJsonConverter))]
        public global::Vercel.ListBillingChargesResponseHostProviderName HostProviderName { get; set; }

        /// <summary>
        /// Always `Vercel`<br/>
        /// Example: Vercel
        /// </summary>
        /// <example>Vercel</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("InvoiceIssuerName")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.ListBillingChargesResponseInvoiceIssuerNameJsonConverter))]
        public global::Vercel.ListBillingChargesResponseInvoiceIssuerName InvoiceIssuerName { get; set; }

        /// <summary>
        /// Cost of the charge before commitment credits are applied. Equal to `EffectiveCost`, since no separate list price is published per charge.<br/>
        /// Example: 12.5F
        /// </summary>
        /// <example>12.5F</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("ListCost")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double ListCost { get; set; }

        /// <summary>
        /// `Committed` when commitment credits cover the charge, `Other` when part or all of it is billed instead, such as overage beyond the commitment, and `Standard` for teams without a commitment.<br/>
        /// Example: Other
        /// </summary>
        /// <example>Other</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("PricingCategory")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.ListBillingChargesResponsePricingCategoryJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vercel.ListBillingChargesResponsePricingCategory PricingCategory { get; set; }

        /// <summary>
        /// Pricing currency (ISO 4217). Always `USD`, including when `PricingUnit` is `MIUs`.<br/>
        /// Example: USD
        /// </summary>
        /// <example>USD</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("PricingCurrency")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.ListBillingChargesResponsePricingCurrencyJsonConverter))]
        public global::Vercel.ListBillingChargesResponsePricingCurrency PricingCurrency { get; set; }

        /// <summary>
        /// Gross cost of the charge before commitment credits are applied, in `PricingUnit`<br/>
        /// Example: 12.5F
        /// </summary>
        /// <example>12.5F</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("PricingQuantity")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double PricingQuantity { get; set; }

        /// <summary>
        /// Unit of `PricingQuantity`: `USD`, or `MIUs` for Enterprise contracts priced in Managed Infrastructure Units<br/>
        /// Example: USD
        /// </summary>
        /// <example>USD</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("PricingUnit")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string PricingUnit { get; set; }

        /// <summary>
        /// Always `Vercel`. Deprecated in FOCUS v1.3 but still required.<br/>
        /// Example: Vercel
        /// </summary>
        /// <example>Vercel</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("ProviderName")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.ListBillingChargesResponseProviderNameJsonConverter))]
        public global::Vercel.ListBillingChargesResponseProviderName ProviderName { get; set; }

        /// <summary>
        /// Always `Vercel`. Deprecated in FOCUS v1.3 but still required.<br/>
        /// Example: Vercel
        /// </summary>
        /// <example>Vercel</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("PublisherName")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.ListBillingChargesResponsePublisherNameJsonConverter))]
        public global::Vercel.ListBillingChargesResponsePublisherName PublisherName { get; set; }

        /// <summary>
        /// Provider-assigned region identifier. Null when the charge is not split by region.<br/>
        /// Example: iad1
        /// </summary>
        /// <example>iad1</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("RegionId")]
        public string? RegionId { get; set; }

        /// <summary>
        /// Display name for the region. Null when `RegionId` is null or has no name.<br/>
        /// Example: Washington, D.C., USA
        /// </summary>
        /// <example>Washington, D.C., USA</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("RegionName")]
        public string? RegionName { get; set; }

        /// <summary>
        /// FOCUS category of the service. `Other` for services without a closer FOCUS category. The Vercel category is in `x_ServiceCategory`.<br/>
        /// Example: Networking
        /// </summary>
        /// <example>Networking</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("ServiceCategory")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.ListBillingChargesResponseServiceCategoryJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vercel.ListBillingChargesResponseServiceCategory ServiceCategory { get; set; }

        /// <summary>
        /// Display name for the service/product<br/>
        /// Example: Edge Requests
        /// </summary>
        /// <example>Edge Requests</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("ServiceName")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string ServiceName { get; set; }

        /// <summary>
        /// Entity making the resource/service available for purchase (v1.3)<br/>
        /// Example: Vercel
        /// </summary>
        /// <example>Vercel</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("ServiceProviderName")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string ServiceProviderName { get; set; }

        /// <summary>
        /// Stable identifier for the charged product or item<br/>
        /// Example: prod_01jvt9p8hmecssvt0bbmvc9wan
        /// </summary>
        /// <example>prod_01jvt9p8hmecssvt0bbmvc9wan</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("SkuId")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string SkuId { get; set; }

        /// <summary>
        /// Identifier for the price applied to the charge. Equal to `SkuId`, which FOCUS allows.<br/>
        /// Example: prod_01jvt9p8hmecssvt0bbmvc9wan
        /// </summary>
        /// <example>prod_01jvt9p8hmecssvt0bbmvc9wan</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("SkuPriceId")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string SkuPriceId { get; set; }

        /// <summary>
        /// Vercel team the charge belongs to. Null on an org root's Organization (unallocated) rows, which no single team used.<br/>
        /// Example: team_nLlpyC6REAqxydlFKbrMDlud
        /// </summary>
        /// <example>team_nLlpyC6REAqxydlFKbrMDlud</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("SubAccountId")]
        public string? SubAccountId { get; set; }

        /// <summary>
        /// Team name, or `Organization (unallocated)`<br/>
        /// Example: Acme
        /// </summary>
        /// <example>Acme</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("SubAccountName")]
        public string? SubAccountName { get; set; }

        /// <summary>
        /// `Team`, or null on Organization (unallocated) rows<br/>
        /// Example: Team
        /// </summary>
        /// <example>Team</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("SubAccountType")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.ListBillingChargesResponseSubAccountTypeJsonConverter))]
        public global::Vercel.ListBillingChargesResponseSubAccountType? SubAccountType { get; set; }

        /// <summary>
        /// Charge metadata including the Vercel ProjectId and ProjectName information<br/>
        /// Example: {"ProjectId":"prj_12HKQaOmR5t5Uy6vdcQsNIiZgHGB","ProjectName":"my-app"}
        /// </summary>
        /// <example>{"ProjectId":"prj_12HKQaOmR5t5Uy6vdcQsNIiZgHGB","ProjectName":"my-app"}</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("Tags")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.Dictionary<string, string> Tags { get; set; }

        /// <summary>
        /// How the row's cost was split between teams. `uncalibrated_estimate` divides billed usage by each team's usage share; `calibrated_estimate` also scales each team to its rated cycle subtotal. Null on rows not split between teams. Product and day totals are billed amounts either way.<br/>
        /// Example: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        /// <example>openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("x_CostAttribution")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.ListBillingChargesResponseXCostAttributionJsonConverter))]
        public global::Vercel.ListBillingChargesResponseXCostAttribution? XCostAttribution { get; set; }

        /// <summary>
        /// Vercel product category, such as `Vercel Functions`. Null when the product has none.<br/>
        /// Example: Vercel Delivery Network
        /// </summary>
        /// <example>Vercel Delivery Network</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("x_ServiceCategory")]
        public string? XServiceCategory { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ListBillingChargesResponse" /> class.
        /// </summary>
        /// <param name="billedCost">
        /// Charge amount serving as the basis for invoicing: the part of the charge not covered by commitment credits<br/>
        /// Example: 2.5F
        /// </param>
        /// <param name="billingAccountId">
        /// The account that is invoiced: the organization ID for a team in an organization with Enterprise teams, otherwise the team ID.<br/>
        /// Example: team_nLlpyC6REAqxydlFKbrMDlud
        /// </param>
        /// <param name="billingAccountName">
        /// Name of the invoiced organization or team<br/>
        /// Example: Acme
        /// </param>
        /// <param name="billingPeriodEnd">
        /// Exclusive end of the invoice period the charge falls in (ISO 8601 UTC)<br/>
        /// Example: 2025-02-01T08:00:00.000Z
        /// </param>
        /// <param name="billingPeriodStart">
        /// Inclusive start of the invoice period the charge falls in (ISO 8601 UTC). Monthly periods stepped from the billed team's current billing period, or calendar months in America/Los_Angeles when it has none.<br/>
        /// Example: 2025-01-01T08:00:00.000Z
        /// </param>
        /// <param name="chargeCategory">
        /// Classification of the charge. `Usage` for measured consumption; `Purchase` for flat-fee or licensed charges without a consumption unit.<br/>
        /// Example: Usage
        /// </param>
        /// <param name="chargeDescription">
        /// Short description of the charge. The service name.<br/>
        /// Example: Edge Requests
        /// </param>
        /// <param name="chargePeriodEnd">
        /// Exclusive end of the charge period (ISO 8601 UTC) - Required in v1.3<br/>
        /// Example: 2025-01-02T08:00:00.000Z
        /// </param>
        /// <param name="chargePeriodStart">
        /// Inclusive start of the charge period (ISO 8601 UTC). Each period is one day starting at midnight in America/Los_Angeles, so 08:00 UTC in winter and 07:00 UTC in summer.<br/>
        /// Example: 2025-01-01T08:00:00.000Z
        /// </param>
        /// <param name="contractedCost">
        /// Cost of the charge at the contracted price, before commitment credits are applied. Equal to `EffectiveCost`.<br/>
        /// Example: 12.5F
        /// </param>
        /// <param name="effectiveCost">
        /// Cost of the charge including the portion covered by commitment credits<br/>
        /// Example: 12.5F
        /// </param>
        /// <param name="listCost">
        /// Cost of the charge before commitment credits are applied. Equal to `EffectiveCost`, since no separate list price is published per charge.<br/>
        /// Example: 12.5F
        /// </param>
        /// <param name="pricingCategory">
        /// `Committed` when commitment credits cover the charge, `Other` when part or all of it is billed instead, such as overage beyond the commitment, and `Standard` for teams without a commitment.<br/>
        /// Example: Other
        /// </param>
        /// <param name="pricingQuantity">
        /// Gross cost of the charge before commitment credits are applied, in `PricingUnit`<br/>
        /// Example: 12.5F
        /// </param>
        /// <param name="pricingUnit">
        /// Unit of `PricingQuantity`: `USD`, or `MIUs` for Enterprise contracts priced in Managed Infrastructure Units<br/>
        /// Example: USD
        /// </param>
        /// <param name="serviceCategory">
        /// FOCUS category of the service. `Other` for services without a closer FOCUS category. The Vercel category is in `x_ServiceCategory`.<br/>
        /// Example: Networking
        /// </param>
        /// <param name="serviceName">
        /// Display name for the service/product<br/>
        /// Example: Edge Requests
        /// </param>
        /// <param name="serviceProviderName">
        /// Entity making the resource/service available for purchase (v1.3)<br/>
        /// Example: Vercel
        /// </param>
        /// <param name="skuId">
        /// Stable identifier for the charged product or item<br/>
        /// Example: prod_01jvt9p8hmecssvt0bbmvc9wan
        /// </param>
        /// <param name="skuPriceId">
        /// Identifier for the price applied to the charge. Equal to `SkuId`, which FOCUS allows.<br/>
        /// Example: prod_01jvt9p8hmecssvt0bbmvc9wan
        /// </param>
        /// <param name="tags">
        /// Charge metadata including the Vercel ProjectId and ProjectName information<br/>
        /// Example: {"ProjectId":"prj_12HKQaOmR5t5Uy6vdcQsNIiZgHGB","ProjectName":"my-app"}
        /// </param>
        /// <param name="billingCurrency">
        /// Currency used for billing (ISO 4217)<br/>
        /// Example: USD
        /// </param>
        /// <param name="chargeClass">
        /// `Correction` marks a row that corrects a previously invoiced billing period. No row does, so this is always null.<br/>
        /// Example: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="consumedQuantity">
        /// Volume of resource consumed. Null when ChargeCategory is not `Usage`; always paired with a non-null ConsumedUnit.<br/>
        /// Example: 6250000
        /// </param>
        /// <param name="consumedUnit">
        /// Unit of measurement for consumed quantity. Null when the charge is not measured in units.<br/>
        /// Example: Requests
        /// </param>
        /// <param name="hostProviderName">
        /// Always `Vercel`<br/>
        /// Example: Vercel
        /// </param>
        /// <param name="invoiceIssuerName">
        /// Always `Vercel`<br/>
        /// Example: Vercel
        /// </param>
        /// <param name="pricingCurrency">
        /// Pricing currency (ISO 4217). Always `USD`, including when `PricingUnit` is `MIUs`.<br/>
        /// Example: USD
        /// </param>
        /// <param name="providerName">
        /// Always `Vercel`. Deprecated in FOCUS v1.3 but still required.<br/>
        /// Example: Vercel
        /// </param>
        /// <param name="publisherName">
        /// Always `Vercel`. Deprecated in FOCUS v1.3 but still required.<br/>
        /// Example: Vercel
        /// </param>
        /// <param name="regionId">
        /// Provider-assigned region identifier. Null when the charge is not split by region.<br/>
        /// Example: iad1
        /// </param>
        /// <param name="regionName">
        /// Display name for the region. Null when `RegionId` is null or has no name.<br/>
        /// Example: Washington, D.C., USA
        /// </param>
        /// <param name="subAccountId">
        /// Vercel team the charge belongs to. Null on an org root's Organization (unallocated) rows, which no single team used.<br/>
        /// Example: team_nLlpyC6REAqxydlFKbrMDlud
        /// </param>
        /// <param name="subAccountName">
        /// Team name, or `Organization (unallocated)`<br/>
        /// Example: Acme
        /// </param>
        /// <param name="subAccountType">
        /// `Team`, or null on Organization (unallocated) rows<br/>
        /// Example: Team
        /// </param>
        /// <param name="xCostAttribution">
        /// How the row's cost was split between teams. `uncalibrated_estimate` divides billed usage by each team's usage share; `calibrated_estimate` also scales each team to its rated cycle subtotal. Null on rows not split between teams. Product and day totals are billed amounts either way.<br/>
        /// Example: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="xServiceCategory">
        /// Vercel product category, such as `Vercel Functions`. Null when the product has none.<br/>
        /// Example: Vercel Delivery Network
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ListBillingChargesResponse(
            double billedCost,
            string billingAccountId,
            string billingAccountName,
            string billingPeriodEnd,
            string billingPeriodStart,
            global::Vercel.ListBillingChargesResponseChargeCategory chargeCategory,
            string chargeDescription,
            string chargePeriodEnd,
            string chargePeriodStart,
            double contractedCost,
            double effectiveCost,
            double listCost,
            global::Vercel.ListBillingChargesResponsePricingCategory pricingCategory,
            double pricingQuantity,
            string pricingUnit,
            global::Vercel.ListBillingChargesResponseServiceCategory serviceCategory,
            string serviceName,
            string serviceProviderName,
            string skuId,
            string skuPriceId,
            global::System.Collections.Generic.Dictionary<string, string> tags,
            global::Vercel.ListBillingChargesResponseBillingCurrency billingCurrency,
            global::Vercel.ListBillingChargesResponseChargeClass? chargeClass,
            double? consumedQuantity,
            string? consumedUnit,
            global::Vercel.ListBillingChargesResponseHostProviderName hostProviderName,
            global::Vercel.ListBillingChargesResponseInvoiceIssuerName invoiceIssuerName,
            global::Vercel.ListBillingChargesResponsePricingCurrency pricingCurrency,
            global::Vercel.ListBillingChargesResponseProviderName providerName,
            global::Vercel.ListBillingChargesResponsePublisherName publisherName,
            string? regionId,
            string? regionName,
            string? subAccountId,
            string? subAccountName,
            global::Vercel.ListBillingChargesResponseSubAccountType? subAccountType,
            global::Vercel.ListBillingChargesResponseXCostAttribution? xCostAttribution,
            string? xServiceCategory)
        {
            this.BilledCost = billedCost;
            this.BillingAccountId = billingAccountId ?? throw new global::System.ArgumentNullException(nameof(billingAccountId));
            this.BillingAccountName = billingAccountName ?? throw new global::System.ArgumentNullException(nameof(billingAccountName));
            this.BillingCurrency = billingCurrency;
            this.BillingPeriodEnd = billingPeriodEnd ?? throw new global::System.ArgumentNullException(nameof(billingPeriodEnd));
            this.BillingPeriodStart = billingPeriodStart ?? throw new global::System.ArgumentNullException(nameof(billingPeriodStart));
            this.ChargeCategory = chargeCategory;
            this.ChargeClass = chargeClass;
            this.ChargeDescription = chargeDescription ?? throw new global::System.ArgumentNullException(nameof(chargeDescription));
            this.ChargePeriodEnd = chargePeriodEnd ?? throw new global::System.ArgumentNullException(nameof(chargePeriodEnd));
            this.ChargePeriodStart = chargePeriodStart ?? throw new global::System.ArgumentNullException(nameof(chargePeriodStart));
            this.ConsumedQuantity = consumedQuantity;
            this.ConsumedUnit = consumedUnit;
            this.ContractedCost = contractedCost;
            this.EffectiveCost = effectiveCost;
            this.HostProviderName = hostProviderName;
            this.InvoiceIssuerName = invoiceIssuerName;
            this.ListCost = listCost;
            this.PricingCategory = pricingCategory;
            this.PricingCurrency = pricingCurrency;
            this.PricingQuantity = pricingQuantity;
            this.PricingUnit = pricingUnit ?? throw new global::System.ArgumentNullException(nameof(pricingUnit));
            this.ProviderName = providerName;
            this.PublisherName = publisherName;
            this.RegionId = regionId;
            this.RegionName = regionName;
            this.ServiceCategory = serviceCategory;
            this.ServiceName = serviceName ?? throw new global::System.ArgumentNullException(nameof(serviceName));
            this.ServiceProviderName = serviceProviderName ?? throw new global::System.ArgumentNullException(nameof(serviceProviderName));
            this.SkuId = skuId ?? throw new global::System.ArgumentNullException(nameof(skuId));
            this.SkuPriceId = skuPriceId ?? throw new global::System.ArgumentNullException(nameof(skuPriceId));
            this.SubAccountId = subAccountId;
            this.SubAccountName = subAccountName;
            this.SubAccountType = subAccountType;
            this.Tags = tags ?? throw new global::System.ArgumentNullException(nameof(tags));
            this.XCostAttribution = xCostAttribution;
            this.XServiceCategory = xServiceCategory;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ListBillingChargesResponse" /> class.
        /// </summary>
        public ListBillingChargesResponse()
        {
        }

    }
}