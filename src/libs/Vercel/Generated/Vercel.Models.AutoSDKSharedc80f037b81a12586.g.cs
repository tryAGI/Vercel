
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AutoSDKSharedc80f037b81a12586
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("decisionHistory")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Vercel.AutoSDKSharedc80f037b81a12586DecisionHistoryItem> DecisionHistory { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("hash")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Hash { get; set; }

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
        public global::Vercel.AutoSDKSharedc80f037b81a12586Modifier? Modifier { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("value")]
        public string? Value { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoSDKSharedc80f037b81a12586" /> class.
        /// </summary>
        /// <param name="decisionHistory"></param>
        /// <param name="hash"></param>
        /// <param name="modifiedAt"></param>
        /// <param name="modifiedBy"></param>
        /// <param name="modifier">
        /// Who last approved or rejected the item, when recorded.
        /// </param>
        /// <param name="value"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AutoSDKSharedc80f037b81a12586(
            global::System.Collections.Generic.IList<global::Vercel.AutoSDKSharedc80f037b81a12586DecisionHistoryItem> decisionHistory,
            string hash,
            double? modifiedAt,
            string? modifiedBy,
            global::Vercel.AutoSDKSharedc80f037b81a12586Modifier? modifier,
            string? value)
        {
            this.DecisionHistory = decisionHistory ?? throw new global::System.ArgumentNullException(nameof(decisionHistory));
            this.Hash = hash ?? throw new global::System.ArgumentNullException(nameof(hash));
            this.ModifiedAt = modifiedAt;
            this.ModifiedBy = modifiedBy;
            this.Modifier = modifier;
            this.Value = value;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoSDKSharedc80f037b81a12586" /> class.
        /// </summary>
        public AutoSDKSharedc80f037b81a12586()
        {
        }

    }
}