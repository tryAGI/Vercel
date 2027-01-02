
#nullable enable

namespace Vercel
{
    /// <summary>
    /// A user rule as surfaced by GET config (the authored glob round-tripped).
    /// </summary>
    public sealed partial class PutPageIntegrityConfigResponseConnectSrcNormalizationRulesUserRule
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("justification")]
        public string? Justification { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("pattern")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Pattern { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PutPageIntegrityConfigResponseConnectSrcNormalizationRulesUserRule" /> class.
        /// </summary>
        /// <param name="pattern"></param>
        /// <param name="justification"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PutPageIntegrityConfigResponseConnectSrcNormalizationRulesUserRule(
            string pattern,
            string? justification)
        {
            this.Justification = justification;
            this.Pattern = pattern ?? throw new global::System.ArgumentNullException(nameof(pattern));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PutPageIntegrityConfigResponseConnectSrcNormalizationRulesUserRule" /> class.
        /// </summary>
        public PutPageIntegrityConfigResponseConnectSrcNormalizationRulesUserRule()
        {
        }

    }
}