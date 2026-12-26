
#nullable enable

namespace Vercel
{
    /// <summary>
    /// A built-in default as surfaced by GET config, with its per-project state.
    /// </summary>
    public sealed partial class PutPageIntegrityConfigResponseConnectSrcNormalizationRulesDefault
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("disabled")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool Disabled { get; set; }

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
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PutPageIntegrityConfigResponseConnectSrcNormalizationRulesDefault" /> class.
        /// </summary>
        /// <param name="disabled"></param>
        /// <param name="id"></param>
        /// <param name="justification"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PutPageIntegrityConfigResponseConnectSrcNormalizationRulesDefault(
            bool disabled,
            string id,
            string? justification)
        {
            this.Disabled = disabled;
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.Justification = justification;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PutPageIntegrityConfigResponseConnectSrcNormalizationRulesDefault" /> class.
        /// </summary>
        public PutPageIntegrityConfigResponseConnectSrcNormalizationRulesDefault()
        {
        }

    }
}