
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class UpsertAiGatewayBudgetRequest
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("scopeType")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.UpsertAiGatewayBudgetRequestScopeTypeJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vercel.UpsertAiGatewayBudgetRequestScopeType ScopeType { get; set; }

        /// <summary>
        /// Required when scopeType is "project".
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("projectId")]
        public string? ProjectId { get; set; }

        /// <summary>
        /// Required when scopeType is "user".
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("userId")]
        public string? UserId { get; set; }

        /// <summary>
        /// Required when scopeType is "app". The id of a Vercel App (`cl_…`).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("appId")]
        public string? AppId { get; set; }

        /// <summary>
        /// Budget limit in dollars. Provide this or `increaseBy`, not both.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("limitAmount")]
        public double? LimitAmount { get; set; }

        /// <summary>
        /// Dollars to add to the current budget, or to the scope's default when it has no budget of its own. Provide this or `limitAmount`, not both. Keeps the current refresh period and BYOK setting unless they are given.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("increaseBy")]
        public double? IncreaseBy { get; set; }

        /// <summary>
        /// Defaults to monthly with `limitAmount`; `increaseBy` keeps the current period. Ignored for a member's own change that lapses (`expiresAt`): it takes the user default's period.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("refreshPeriod")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.UpsertAiGatewayBudgetRequestRefreshPeriodJsonConverter))]
        public global::Vercel.UpsertAiGatewayBudgetRequestRefreshPeriod? RefreshPeriod { get; set; }

        /// <summary>
        /// Whether BYOK usage counts toward this budget. When omitted, an existing budget keeps its setting, and a new budget, or one removed and added again, gets `false`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("includeByokInQuota")]
        public bool? IncludeByokInQuota { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("alertThresholds")]
        public global::System.Collections.Generic.IList<double>? AlertThresholds { get; set; }

        /// <summary>
        /// Why the budget is being changed, up to 500 characters. Recorded in the activity log and audit log drains, and sent in the ai-gateway.budget.updated webhook.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("justification")]
        public string? Justification { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UpsertAiGatewayBudgetRequest" /> class.
        /// </summary>
        /// <param name="scopeType"></param>
        /// <param name="projectId">
        /// Required when scopeType is "project".
        /// </param>
        /// <param name="userId">
        /// Required when scopeType is "user".
        /// </param>
        /// <param name="appId">
        /// Required when scopeType is "app". The id of a Vercel App (`cl_…`).
        /// </param>
        /// <param name="limitAmount">
        /// Budget limit in dollars. Provide this or `increaseBy`, not both.
        /// </param>
        /// <param name="increaseBy">
        /// Dollars to add to the current budget, or to the scope's default when it has no budget of its own. Provide this or `limitAmount`, not both. Keeps the current refresh period and BYOK setting unless they are given.
        /// </param>
        /// <param name="refreshPeriod">
        /// Defaults to monthly with `limitAmount`; `increaseBy` keeps the current period. Ignored for a member's own change that lapses (`expiresAt`): it takes the user default's period.
        /// </param>
        /// <param name="includeByokInQuota">
        /// Whether BYOK usage counts toward this budget. When omitted, an existing budget keeps its setting, and a new budget, or one removed and added again, gets `false`.
        /// </param>
        /// <param name="alertThresholds"></param>
        /// <param name="justification">
        /// Why the budget is being changed, up to 500 characters. Recorded in the activity log and audit log drains, and sent in the ai-gateway.budget.updated webhook.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UpsertAiGatewayBudgetRequest(
            global::Vercel.UpsertAiGatewayBudgetRequestScopeType scopeType,
            string? projectId,
            string? userId,
            string? appId,
            double? limitAmount,
            double? increaseBy,
            global::Vercel.UpsertAiGatewayBudgetRequestRefreshPeriod? refreshPeriod,
            bool? includeByokInQuota,
            global::System.Collections.Generic.IList<double>? alertThresholds,
            string? justification)
        {
            this.ScopeType = scopeType;
            this.ProjectId = projectId;
            this.UserId = userId;
            this.AppId = appId;
            this.LimitAmount = limitAmount;
            this.IncreaseBy = increaseBy;
            this.RefreshPeriod = refreshPeriod;
            this.IncludeByokInQuota = includeByokInQuota;
            this.AlertThresholds = alertThresholds;
            this.Justification = justification;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpsertAiGatewayBudgetRequest" /> class.
        /// </summary>
        public UpsertAiGatewayBudgetRequest()
        {
        }

    }
}