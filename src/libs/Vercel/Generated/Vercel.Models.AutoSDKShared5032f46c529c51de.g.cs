
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AutoSDKShared5032f46c529c51de
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("allowlistedValue")]
        public string? AllowlistedValue { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("allowlistScope")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.AutoSDKShared5032f46c529c51deAllowlistScopeJsonConverter))]
        public global::Vercel.AutoSDKShared5032f46c529c51deAllowlistScope? AllowlistScope { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("approvalScope")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.AutoSDKShared5032f46c529c51deApprovalScopeJsonConverter))]
        public global::Vercel.AutoSDKShared5032f46c529c51deApprovalScope? ApprovalScope { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("decisionHistory")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Vercel.AutoSDKShared5032f46c529c51deDecisionHistoryItem> DecisionHistory { get; set; }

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
        /// Recent distinct scripts that initiated connections to this target (CSP `source-file`), newest-first: a third-party URL or the `FIRST_PARTY_INITIATING_SCRIPT` marker. `[]` on legacy rows.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("initiatingScripts")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> InitiatingScripts { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("justification")]
        public string? Justification { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("kind")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.AutoSDKShared5032f46c529c51deKindJsonConverter))]
        public global::Vercel.AutoSDKShared5032f46c529c51deKind Kind { get; set; }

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
        public global::Vercel.AutoSDKShared5032f46c529c51deModifier? Modifier { get; set; }

        /// <summary>
        /// Provenance recorded on a ConnectSrc row describing the normalization that produced its stored (canonical) URL. Absent on rows written before normalization shipped or while the rollout flag is off; treat absent as "not normalized".
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("normalization")]
        public global::Vercel.AutoSDKShared5032f46c529c51deNormalization? Normalization { get; set; }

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
        /// Recent distinct page paths this connect-src target was observed on, newest-first. Absent on legacy rows; surfaced as `[]`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("seenOnPages")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> SeenOnPages { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("source")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.AutoSDKShared5032f46c529c51deSourceJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vercel.AutoSDKShared5032f46c529c51deSource Source { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.AutoSDKShared5032f46c529c51deStatusJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vercel.AutoSDKShared5032f46c529c51deStatus Status { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoSDKShared5032f46c529c51de" /> class.
        /// </summary>
        /// <param name="decisionHistory"></param>
        /// <param name="firstSeen"></param>
        /// <param name="id"></param>
        /// <param name="initiatingScripts">
        /// Recent distinct scripts that initiated connections to this target (CSP `source-file`), newest-first: a third-party URL or the `FIRST_PARTY_INITIATING_SCRIPT` marker. `[]` on legacy rows.
        /// </param>
        /// <param name="lastSeen"></param>
        /// <param name="seenInPreview"></param>
        /// <param name="seenInProduction"></param>
        /// <param name="seenOnPages">
        /// Recent distinct page paths this connect-src target was observed on, newest-first. Absent on legacy rows; surfaced as `[]`.
        /// </param>
        /// <param name="source"></param>
        /// <param name="status"></param>
        /// <param name="allowlistedValue"></param>
        /// <param name="allowlistScope"></param>
        /// <param name="approvalScope"></param>
        /// <param name="justification"></param>
        /// <param name="kind"></param>
        /// <param name="modifiedAt"></param>
        /// <param name="modifiedBy"></param>
        /// <param name="modifier">
        /// Who last approved or rejected the item, when recorded.
        /// </param>
        /// <param name="normalization">
        /// Provenance recorded on a ConnectSrc row describing the normalization that produced its stored (canonical) URL. Absent on rows written before normalization shipped or while the rollout flag is off; treat absent as "not normalized".
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AutoSDKShared5032f46c529c51de(
            global::System.Collections.Generic.IList<global::Vercel.AutoSDKShared5032f46c529c51deDecisionHistoryItem> decisionHistory,
            double firstSeen,
            string id,
            global::System.Collections.Generic.IList<string> initiatingScripts,
            double lastSeen,
            bool seenInPreview,
            bool seenInProduction,
            global::System.Collections.Generic.IList<string> seenOnPages,
            global::Vercel.AutoSDKShared5032f46c529c51deSource source,
            global::Vercel.AutoSDKShared5032f46c529c51deStatus status,
            string? allowlistedValue,
            global::Vercel.AutoSDKShared5032f46c529c51deAllowlistScope? allowlistScope,
            global::Vercel.AutoSDKShared5032f46c529c51deApprovalScope? approvalScope,
            string? justification,
            global::Vercel.AutoSDKShared5032f46c529c51deKind kind,
            double? modifiedAt,
            string? modifiedBy,
            global::Vercel.AutoSDKShared5032f46c529c51deModifier? modifier,
            global::Vercel.AutoSDKShared5032f46c529c51deNormalization? normalization)
        {
            this.AllowlistedValue = allowlistedValue;
            this.AllowlistScope = allowlistScope;
            this.ApprovalScope = approvalScope;
            this.DecisionHistory = decisionHistory ?? throw new global::System.ArgumentNullException(nameof(decisionHistory));
            this.FirstSeen = firstSeen;
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.InitiatingScripts = initiatingScripts ?? throw new global::System.ArgumentNullException(nameof(initiatingScripts));
            this.Justification = justification;
            this.Kind = kind;
            this.LastSeen = lastSeen;
            this.ModifiedAt = modifiedAt;
            this.ModifiedBy = modifiedBy;
            this.Modifier = modifier;
            this.Normalization = normalization;
            this.SeenInPreview = seenInPreview;
            this.SeenInProduction = seenInProduction;
            this.SeenOnPages = seenOnPages ?? throw new global::System.ArgumentNullException(nameof(seenOnPages));
            this.Source = source;
            this.Status = status;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoSDKShared5032f46c529c51de" /> class.
        /// </summary>
        public AutoSDKShared5032f46c529c51de()
        {
        }

    }
}