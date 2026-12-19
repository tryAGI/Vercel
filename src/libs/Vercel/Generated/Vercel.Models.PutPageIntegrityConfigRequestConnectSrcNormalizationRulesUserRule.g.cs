
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class PutPageIntegrityConfigRequestConnectSrcNormalizationRulesUserRule
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("pattern")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Pattern { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("justification")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Justification { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PutPageIntegrityConfigRequestConnectSrcNormalizationRulesUserRule" /> class.
        /// </summary>
        /// <param name="pattern"></param>
        /// <param name="justification"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PutPageIntegrityConfigRequestConnectSrcNormalizationRulesUserRule(
            string pattern,
            string justification)
        {
            this.Pattern = pattern ?? throw new global::System.ArgumentNullException(nameof(pattern));
            this.Justification = justification ?? throw new global::System.ArgumentNullException(nameof(justification));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PutPageIntegrityConfigRequestConnectSrcNormalizationRulesUserRule" /> class.
        /// </summary>
        public PutPageIntegrityConfigRequestConnectSrcNormalizationRulesUserRule()
        {
        }

    }
}