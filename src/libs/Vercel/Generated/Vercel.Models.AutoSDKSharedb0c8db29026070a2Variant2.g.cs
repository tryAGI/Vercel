
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Index-aligned with the request's items.
    /// </summary>
    public sealed partial class AutoSDKSharedb0c8db29026070a2Variant2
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
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.AutoSDKSharedb0c8db29026070a2Variant2KindJsonConverter))]
        public global::Vercel.AutoSDKSharedb0c8db29026070a2Variant2Kind Kind { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("modifiedBy")]
        public string? ModifiedBy { get; set; }

        /// <summary>
        /// Who made the decision.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("modifier")]
        public global::Vercel.AutoSDKSharedb0c8db29026070a2Variant2Modifier? Modifier { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.AutoSDKSharedb0c8db29026070a2Variant2StatusJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vercel.AutoSDKSharedb0c8db29026070a2Variant2Status Status { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoSDKSharedb0c8db29026070a2Variant2" /> class.
        /// </summary>
        /// <param name="hash"></param>
        /// <param name="id"></param>
        /// <param name="status"></param>
        /// <param name="justification"></param>
        /// <param name="kind"></param>
        /// <param name="modifiedBy"></param>
        /// <param name="modifier">
        /// Who made the decision.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AutoSDKSharedb0c8db29026070a2Variant2(
            string hash,
            string id,
            global::Vercel.AutoSDKSharedb0c8db29026070a2Variant2Status status,
            string? justification,
            global::Vercel.AutoSDKSharedb0c8db29026070a2Variant2Kind kind,
            string? modifiedBy,
            global::Vercel.AutoSDKSharedb0c8db29026070a2Variant2Modifier? modifier)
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
        /// Initializes a new instance of the <see cref="AutoSDKSharedb0c8db29026070a2Variant2" /> class.
        /// </summary>
        public AutoSDKSharedb0c8db29026070a2Variant2()
        {
        }

    }
}