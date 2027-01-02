
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AutoSDKShared6b0410b84d032651
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("approvalRuleKey")]
        public string? ApprovalRuleKey { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("approvalScope")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.AutoSDKShared6b0410b84d032651ApprovalScopeJsonConverter))]
        public global::Vercel.AutoSDKShared6b0410b84d032651ApprovalScope? ApprovalScope { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("astHash")]
        public string? AstHash { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("contentHash")]
        public string? ContentHash { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("decisionHistory")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Vercel.AutoSDKShared6b0410b84d032651DecisionHistoryItem> DecisionHistory { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("firstSeen")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double FirstSeen { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("justification")]
        public string? Justification { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("kind")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.AutoSDKShared6b0410b84d032651KindJsonConverter))]
        public global::Vercel.AutoSDKShared6b0410b84d032651Kind Kind { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("lastChecked")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double LastChecked { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("lastSeen")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double LastSeen { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("modifiedAt")]
        public double? ModifiedAt { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("modifiedBy")]
        public string? ModifiedBy { get; set; }

        /// <summary>
        /// Who last approved or rejected the item, when recorded.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("modifier")]
        public global::Vercel.AutoSDKShared6b0410b84d032651Modifier? Modifier { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("seenInPreview")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool SeenInPreview { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("seenInProduction")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool SeenInProduction { get; set; }

        /// <summary>
        /// Recent distinct page paths this script was observed on, newest-first. Absent on legacy rows; surfaced as `[]`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("seenOnPages")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> SeenOnPages { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("source")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.AutoSDKShared6b0410b84d032651SourceJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vercel.AutoSDKShared6b0410b84d032651Source Source { get; set; }

        /// <summary>
        /// Static capability signals extracted from a script body at scan time.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("staticSignals")]
        public global::Vercel.AutoSDKShared6b0410b84d032651StaticSignals? StaticSignals { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.AutoSDKShared6b0410b84d032651StatusJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vercel.AutoSDKShared6b0410b84d032651Status Status { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoSDKShared6b0410b84d032651" /> class.
        /// </summary>
        /// <param name="decisionHistory"></param>
        /// <param name="firstSeen"></param>
        /// <param name="id"></param>
        /// <param name="lastChecked"></param>
        /// <param name="lastSeen"></param>
        /// <param name="seenInPreview"></param>
        /// <param name="seenInProduction"></param>
        /// <param name="seenOnPages">
        /// Recent distinct page paths this script was observed on, newest-first. Absent on legacy rows; surfaced as `[]`.
        /// </param>
        /// <param name="source"></param>
        /// <param name="status"></param>
        /// <param name="approvalRuleKey"></param>
        /// <param name="approvalScope"></param>
        /// <param name="astHash"></param>
        /// <param name="contentHash"></param>
        /// <param name="justification"></param>
        /// <param name="kind"></param>
        /// <param name="modifiedAt"></param>
        /// <param name="modifiedBy"></param>
        /// <param name="modifier">
        /// Who last approved or rejected the item, when recorded.
        /// </param>
        /// <param name="staticSignals">
        /// Static capability signals extracted from a script body at scan time.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AutoSDKShared6b0410b84d032651(
            global::System.Collections.Generic.IList<global::Vercel.AutoSDKShared6b0410b84d032651DecisionHistoryItem> decisionHistory,
            double firstSeen,
            string id,
            double lastChecked,
            double lastSeen,
            bool seenInPreview,
            bool seenInProduction,
            global::System.Collections.Generic.IList<string> seenOnPages,
            global::Vercel.AutoSDKShared6b0410b84d032651Source source,
            global::Vercel.AutoSDKShared6b0410b84d032651Status status,
            string? approvalRuleKey,
            global::Vercel.AutoSDKShared6b0410b84d032651ApprovalScope? approvalScope,
            string? astHash,
            string? contentHash,
            string? justification,
            global::Vercel.AutoSDKShared6b0410b84d032651Kind kind,
            double? modifiedAt,
            string? modifiedBy,
            global::Vercel.AutoSDKShared6b0410b84d032651Modifier? modifier,
            global::Vercel.AutoSDKShared6b0410b84d032651StaticSignals? staticSignals)
        {
            this.ApprovalRuleKey = approvalRuleKey;
            this.ApprovalScope = approvalScope;
            this.AstHash = astHash;
            this.ContentHash = contentHash;
            this.DecisionHistory = decisionHistory ?? throw new global::System.ArgumentNullException(nameof(decisionHistory));
            this.FirstSeen = firstSeen;
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.Justification = justification;
            this.Kind = kind;
            this.LastChecked = lastChecked;
            this.LastSeen = lastSeen;
            this.ModifiedAt = modifiedAt;
            this.ModifiedBy = modifiedBy;
            this.Modifier = modifier;
            this.SeenInPreview = seenInPreview;
            this.SeenInProduction = seenInProduction;
            this.SeenOnPages = seenOnPages ?? throw new global::System.ArgumentNullException(nameof(seenOnPages));
            this.Source = source;
            this.StaticSignals = staticSignals;
            this.Status = status;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoSDKShared6b0410b84d032651" /> class.
        /// </summary>
        public AutoSDKShared6b0410b84d032651()
        {
        }

    }
}