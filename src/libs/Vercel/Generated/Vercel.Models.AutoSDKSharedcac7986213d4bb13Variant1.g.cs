
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AutoSDKSharedcac7986213d4bb13Variant1
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("approvalScope")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.AutoSDKSharedcac7986213d4bb13Variant1ApprovalScopeJsonConverter))]
        public global::Vercel.AutoSDKSharedcac7986213d4bb13Variant1ApprovalScope? ApprovalScope { get; set; }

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
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.AutoSDKSharedcac7986213d4bb13Variant1KindJsonConverter))]
        public global::Vercel.AutoSDKSharedcac7986213d4bb13Variant1Kind Kind { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("modifiedBy")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string ModifiedBy { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("modifier")]
        public global::Vercel.AutoSDKSharedcac7986213d4bb13Variant1Modifier? Modifier { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.AutoSDKSharedcac7986213d4bb13Variant1StatusJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vercel.AutoSDKSharedcac7986213d4bb13Variant1Status Status { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoSDKSharedcac7986213d4bb13Variant1" /> class.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="modifiedBy"></param>
        /// <param name="status"></param>
        /// <param name="approvalScope"></param>
        /// <param name="justification"></param>
        /// <param name="kind"></param>
        /// <param name="modifier"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AutoSDKSharedcac7986213d4bb13Variant1(
            string id,
            string modifiedBy,
            global::Vercel.AutoSDKSharedcac7986213d4bb13Variant1Status status,
            global::Vercel.AutoSDKSharedcac7986213d4bb13Variant1ApprovalScope? approvalScope,
            string? justification,
            global::Vercel.AutoSDKSharedcac7986213d4bb13Variant1Kind kind,
            global::Vercel.AutoSDKSharedcac7986213d4bb13Variant1Modifier? modifier)
        {
            this.ApprovalScope = approvalScope;
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.Justification = justification;
            this.Kind = kind;
            this.ModifiedBy = modifiedBy ?? throw new global::System.ArgumentNullException(nameof(modifiedBy));
            this.Modifier = modifier;
            this.Status = status;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoSDKSharedcac7986213d4bb13Variant1" /> class.
        /// </summary>
        public AutoSDKSharedcac7986213d4bb13Variant1()
        {
        }

    }
}