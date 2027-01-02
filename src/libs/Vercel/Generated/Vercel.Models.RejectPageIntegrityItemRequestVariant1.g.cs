
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class RejectPageIntegrityItemRequestVariant1
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("kind")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.RejectPageIntegrityItemRequestVariant1KindJsonConverter))]
        public global::Vercel.RejectPageIntegrityItemRequestVariant1Kind Kind { get; set; }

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
        /// Initializes a new instance of the <see cref="RejectPageIntegrityItemRequestVariant1" /> class.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="kind"></param>
        /// <param name="justification"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public RejectPageIntegrityItemRequestVariant1(
            string id,
            global::Vercel.RejectPageIntegrityItemRequestVariant1Kind kind,
            string? justification)
        {
            this.Kind = kind;
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.Justification = justification;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="RejectPageIntegrityItemRequestVariant1" /> class.
        /// </summary>
        public RejectPageIntegrityItemRequestVariant1()
        {
        }

    }
}