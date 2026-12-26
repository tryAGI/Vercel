
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AutoSDKSharedcac7986213d4bb13Variant3
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("allowlistScope")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.AutoSDKSharedcac7986213d4bb13Variant3AllowlistScopeJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vercel.AutoSDKSharedcac7986213d4bb13Variant3AllowlistScope AllowlistScope { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("approvalScope")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.AutoSDKSharedcac7986213d4bb13Variant3ApprovalScopeJsonConverter))]
        public global::Vercel.AutoSDKSharedcac7986213d4bb13Variant3ApprovalScope? ApprovalScope { get; set; }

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
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.AutoSDKSharedcac7986213d4bb13Variant3KindJsonConverter))]
        public global::Vercel.AutoSDKSharedcac7986213d4bb13Variant3Kind Kind { get; set; }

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
        public global::Vercel.AutoSDKSharedcac7986213d4bb13Variant3Modifier? Modifier { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.AutoSDKSharedcac7986213d4bb13Variant3StatusJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vercel.AutoSDKSharedcac7986213d4bb13Variant3Status Status { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoSDKSharedcac7986213d4bb13Variant3" /> class.
        /// </summary>
        /// <param name="allowlistScope"></param>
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
        public AutoSDKSharedcac7986213d4bb13Variant3(
            global::Vercel.AutoSDKSharedcac7986213d4bb13Variant3AllowlistScope allowlistScope,
            string id,
            string modifiedBy,
            global::Vercel.AutoSDKSharedcac7986213d4bb13Variant3Status status,
            global::Vercel.AutoSDKSharedcac7986213d4bb13Variant3ApprovalScope? approvalScope,
            string? justification,
            global::Vercel.AutoSDKSharedcac7986213d4bb13Variant3Kind kind,
            global::Vercel.AutoSDKSharedcac7986213d4bb13Variant3Modifier? modifier)
        {
            this.AllowlistScope = allowlistScope;
            this.ApprovalScope = approvalScope;
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.Justification = justification;
            this.Kind = kind;
            this.ModifiedBy = modifiedBy ?? throw new global::System.ArgumentNullException(nameof(modifiedBy));
            this.Modifier = modifier;
            this.Status = status;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoSDKSharedcac7986213d4bb13Variant3" /> class.
        /// </summary>
        public AutoSDKSharedcac7986213d4bb13Variant3()
        {
        }

    }
}