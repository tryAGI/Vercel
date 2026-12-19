
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Index-aligned with the request's items.
    /// </summary>
    public sealed partial class AutoSDKSharedb0c8db29026070a2Variant1
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("approvalScope")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.AutoSDKSharedb0c8db29026070a2Variant1ApprovalScopeJsonConverter))]
        public global::Vercel.AutoSDKSharedb0c8db29026070a2Variant1ApprovalScope? ApprovalScope { get; set; }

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
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.AutoSDKSharedb0c8db29026070a2Variant1KindJsonConverter))]
        public global::Vercel.AutoSDKSharedb0c8db29026070a2Variant1Kind Kind { get; set; }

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
        public required global::Vercel.AutoSDKSharedb0c8db29026070a2Variant1Modifier Modifier { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.AutoSDKSharedb0c8db29026070a2Variant1StatusJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vercel.AutoSDKSharedb0c8db29026070a2Variant1Status Status { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoSDKSharedb0c8db29026070a2Variant1" /> class.
        /// </summary>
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
        public AutoSDKSharedb0c8db29026070a2Variant1(
            string id,
            string modifiedBy,
            global::Vercel.AutoSDKSharedb0c8db29026070a2Variant1Modifier modifier,
            global::Vercel.AutoSDKSharedb0c8db29026070a2Variant1Status status,
            global::Vercel.AutoSDKSharedb0c8db29026070a2Variant1ApprovalScope? approvalScope,
            string? justification,
            global::Vercel.AutoSDKSharedb0c8db29026070a2Variant1Kind kind)
        {
            this.ApprovalScope = approvalScope;
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.Justification = justification;
            this.Kind = kind;
            this.ModifiedBy = modifiedBy ?? throw new global::System.ArgumentNullException(nameof(modifiedBy));
            this.Modifier = modifier ?? throw new global::System.ArgumentNullException(nameof(modifier));
            this.Status = status;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoSDKSharedb0c8db29026070a2Variant1" /> class.
        /// </summary>
        public AutoSDKSharedb0c8db29026070a2Variant1()
        {
        }

    }
}