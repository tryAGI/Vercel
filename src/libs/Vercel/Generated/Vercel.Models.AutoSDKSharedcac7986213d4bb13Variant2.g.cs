
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AutoSDKSharedcac7986213d4bb13Variant2
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("hash")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Hash { get; set; }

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
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.AutoSDKSharedcac7986213d4bb13Variant2KindJsonConverter))]
        public global::Vercel.AutoSDKSharedcac7986213d4bb13Variant2Kind Kind { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("modifiedBy")]
        public string? ModifiedBy { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("modifier")]
        public global::Vercel.AutoSDKSharedcac7986213d4bb13Variant2Modifier? Modifier { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.AutoSDKSharedcac7986213d4bb13Variant2StatusJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vercel.AutoSDKSharedcac7986213d4bb13Variant2Status Status { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoSDKSharedcac7986213d4bb13Variant2" /> class.
        /// </summary>
        /// <param name="hash"></param>
        /// <param name="id"></param>
        /// <param name="status"></param>
        /// <param name="justification"></param>
        /// <param name="kind"></param>
        /// <param name="modifiedBy"></param>
        /// <param name="modifier"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AutoSDKSharedcac7986213d4bb13Variant2(
            string hash,
            string id,
            global::Vercel.AutoSDKSharedcac7986213d4bb13Variant2Status status,
            string? justification,
            global::Vercel.AutoSDKSharedcac7986213d4bb13Variant2Kind kind,
            string? modifiedBy,
            global::Vercel.AutoSDKSharedcac7986213d4bb13Variant2Modifier? modifier)
        {
            this.Hash = hash ?? throw new global::System.ArgumentNullException(nameof(hash));
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.Justification = justification;
            this.Kind = kind;
            this.ModifiedBy = modifiedBy;
            this.Modifier = modifier;
            this.Status = status;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoSDKSharedcac7986213d4bb13Variant2" /> class.
        /// </summary>
        public AutoSDKSharedcac7986213d4bb13Variant2()
        {
        }

    }
}