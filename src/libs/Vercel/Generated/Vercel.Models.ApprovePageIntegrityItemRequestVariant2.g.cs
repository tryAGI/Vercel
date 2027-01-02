
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ApprovePageIntegrityItemRequestVariant2
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("kind")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.ApprovePageIntegrityItemRequestVariant2KindJsonConverter))]
        public global::Vercel.ApprovePageIntegrityItemRequestVariant2Kind Kind { get; set; }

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
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Justification { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("hash")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Hash { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ApprovePageIntegrityItemRequestVariant2" /> class.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="justification"></param>
        /// <param name="hash"></param>
        /// <param name="kind"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ApprovePageIntegrityItemRequestVariant2(
            string id,
            string justification,
            string hash,
            global::Vercel.ApprovePageIntegrityItemRequestVariant2Kind kind)
        {
            this.Kind = kind;
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.Justification = justification ?? throw new global::System.ArgumentNullException(nameof(justification));
            this.Hash = hash ?? throw new global::System.ArgumentNullException(nameof(hash));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ApprovePageIntegrityItemRequestVariant2" /> class.
        /// </summary>
        public ApprovePageIntegrityItemRequestVariant2()
        {
        }

    }
}