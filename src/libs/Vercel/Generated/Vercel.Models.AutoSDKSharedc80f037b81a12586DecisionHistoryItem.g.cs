
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AutoSDKSharedc80f037b81a12586DecisionHistoryItem
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("actor")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vercel.AutoSDKSharedc80f037b81a12586DecisionHistoryItemActor Actor { get; set; }

        /// <summary>
        /// Canonical key of the script-approval rule that granted this decision.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("approvalRuleKey")]
        public string? ApprovalRuleKey { get; set; }

        /// <summary>
        /// For scripts: the `contentHash` at decision time (may be null on a resource that hasn't been scanned yet). For header hashes: the CSP hash itself (redundant with the map key, included for symmetry with scripts and so callers consuming a flat list don't need the key).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("hash")]
        public string? Hash { get; set; }

        /// <summary>
        /// Justification supplied by the caller.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("justification")]
        public string? Justification { get; set; }

        /// <summary>
        /// Creation time of the rule, snapshotted so deleted rules remain auditable.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("ruleCreatedAt")]
        public double? RuleCreatedAt { get; set; }

        /// <summary>
        /// Optional provenance for decisions automated by a standing script rule.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("source")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.AutoSDKSharedc80f037b81a12586DecisionHistoryItemSourceJsonConverter))]
        public global::Vercel.AutoSDKSharedc80f037b81a12586DecisionHistoryItemSource? Source { get; set; }

        /// <summary>
        /// Action taken. Reuses the `'approved' | 'rejected'` subset of `ResourceStatus` so consumers can compare entries against the resource's current status without a separate enum.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.AutoSDKSharedc80f037b81a12586DecisionHistoryItemStatusJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vercel.AutoSDKSharedc80f037b81a12586DecisionHistoryItemStatus Status { get; set; }

        /// <summary>
        /// Epoch ms at which the action committed.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("timestamp")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double Timestamp { get; set; }

        /// <summary>
        /// User who performed the action.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("userId")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string UserId { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoSDKSharedc80f037b81a12586DecisionHistoryItem" /> class.
        /// </summary>
        /// <param name="actor"></param>
        /// <param name="status">
        /// Action taken. Reuses the `'approved' | 'rejected'` subset of `ResourceStatus` so consumers can compare entries against the resource's current status without a separate enum.
        /// </param>
        /// <param name="timestamp">
        /// Epoch ms at which the action committed.
        /// </param>
        /// <param name="userId">
        /// User who performed the action.
        /// </param>
        /// <param name="approvalRuleKey">
        /// Canonical key of the script-approval rule that granted this decision.
        /// </param>
        /// <param name="hash">
        /// For scripts: the `contentHash` at decision time (may be null on a resource that hasn't been scanned yet). For header hashes: the CSP hash itself (redundant with the map key, included for symmetry with scripts and so callers consuming a flat list don't need the key).
        /// </param>
        /// <param name="justification">
        /// Justification supplied by the caller.
        /// </param>
        /// <param name="ruleCreatedAt">
        /// Creation time of the rule, snapshotted so deleted rules remain auditable.
        /// </param>
        /// <param name="source">
        /// Optional provenance for decisions automated by a standing script rule.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AutoSDKSharedc80f037b81a12586DecisionHistoryItem(
            global::Vercel.AutoSDKSharedc80f037b81a12586DecisionHistoryItemActor actor,
            global::Vercel.AutoSDKSharedc80f037b81a12586DecisionHistoryItemStatus status,
            double timestamp,
            string userId,
            string? approvalRuleKey,
            string? hash,
            string? justification,
            double? ruleCreatedAt,
            global::Vercel.AutoSDKSharedc80f037b81a12586DecisionHistoryItemSource? source)
        {
            this.Actor = actor ?? throw new global::System.ArgumentNullException(nameof(actor));
            this.ApprovalRuleKey = approvalRuleKey;
            this.Hash = hash;
            this.Justification = justification;
            this.RuleCreatedAt = ruleCreatedAt;
            this.Source = source;
            this.Status = status;
            this.Timestamp = timestamp;
            this.UserId = userId ?? throw new global::System.ArgumentNullException(nameof(userId));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoSDKSharedc80f037b81a12586DecisionHistoryItem" /> class.
        /// </summary>
        public AutoSDKSharedc80f037b81a12586DecisionHistoryItem()
        {
        }

    }
}