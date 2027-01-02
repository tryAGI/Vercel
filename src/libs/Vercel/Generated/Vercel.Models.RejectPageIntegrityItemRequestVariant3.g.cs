
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class RejectPageIntegrityItemRequestVariant3
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("kind")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.RejectPageIntegrityItemRequestVariant3KindJsonConverter))]
        public global::Vercel.RejectPageIntegrityItemRequestVariant3Kind Kind { get; set; }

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
        [global::System.Text.Json.Serialization.JsonPropertyName("allowlistScope")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.RejectPageIntegrityItemRequestVariant3AllowlistScopeJsonConverter))]
        public global::Vercel.RejectPageIntegrityItemRequestVariant3AllowlistScope? AllowlistScope { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="RejectPageIntegrityItemRequestVariant3" /> class.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="kind"></param>
        /// <param name="justification"></param>
        /// <param name="allowlistScope"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public RejectPageIntegrityItemRequestVariant3(
            string id,
            global::Vercel.RejectPageIntegrityItemRequestVariant3Kind kind,
            string? justification,
            global::Vercel.RejectPageIntegrityItemRequestVariant3AllowlistScope? allowlistScope)
        {
            this.Kind = kind;
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.Justification = justification;
            this.AllowlistScope = allowlistScope;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="RejectPageIntegrityItemRequestVariant3" /> class.
        /// </summary>
        public RejectPageIntegrityItemRequestVariant3()
        {
        }

    }
}