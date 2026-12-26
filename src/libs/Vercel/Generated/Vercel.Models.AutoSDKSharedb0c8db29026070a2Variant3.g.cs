
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Index-aligned with the request's items.
    /// </summary>
    public sealed partial class AutoSDKSharedb0c8db29026070a2Variant3
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("allowlistScope")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.AutoSDKSharedb0c8db29026070a2Variant3AllowlistScopeJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vercel.AutoSDKSharedb0c8db29026070a2Variant3AllowlistScope AllowlistScope { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("approvalScope")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.AutoSDKSharedb0c8db29026070a2Variant3ApprovalScopeJsonConverter))]
        public global::Vercel.AutoSDKSharedb0c8db29026070a2Variant3ApprovalScope? ApprovalScope { get; set; }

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
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.AutoSDKSharedb0c8db29026070a2Variant3KindJsonConverter))]
        public global::Vercel.AutoSDKSharedb0c8db29026070a2Variant3Kind Kind { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("modifiedBy")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string ModifiedBy { get; set; }

        /// <summary>
        /// Who made the decision.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("modifier")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vercel.AutoSDKSharedb0c8db29026070a2Variant3Modifier Modifier { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.AutoSDKSharedb0c8db29026070a2Variant3StatusJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vercel.AutoSDKSharedb0c8db29026070a2Variant3Status Status { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoSDKSharedb0c8db29026070a2Variant3" /> class.
        /// </summary>
        /// <param name="allowlistScope"></param>
        /// <param name="id"></param>
        /// <param name="modifiedBy"></param>
        /// <param name="modifier">
        /// Who made the decision.
        /// </param>
        /// <param name="status"></param>
        /// <param name="approvalScope"></param>
        /// <param name="justification"></param>
        /// <param name="kind"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AutoSDKSharedb0c8db29026070a2Variant3(
            global::Vercel.AutoSDKSharedb0c8db29026070a2Variant3AllowlistScope allowlistScope,
            string id,
            string modifiedBy,
            global::Vercel.AutoSDKSharedb0c8db29026070a2Variant3Modifier modifier,
            global::Vercel.AutoSDKSharedb0c8db29026070a2Variant3Status status,
            global::Vercel.AutoSDKSharedb0c8db29026070a2Variant3ApprovalScope? approvalScope,
            string? justification,
            global::Vercel.AutoSDKSharedb0c8db29026070a2Variant3Kind kind)
        {
            this.AllowlistScope = allowlistScope;
            this.ApprovalScope = approvalScope;
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.Justification = justification;
            this.Kind = kind;
            this.ModifiedBy = modifiedBy ?? throw new global::System.ArgumentNullException(nameof(modifiedBy));
            this.Modifier = modifier ?? throw new global::System.ArgumentNullException(nameof(modifier));
            this.Status = status;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoSDKSharedb0c8db29026070a2Variant3" /> class.
        /// </summary>
        public AutoSDKSharedb0c8db29026070a2Variant3()
        {
        }

    }
}