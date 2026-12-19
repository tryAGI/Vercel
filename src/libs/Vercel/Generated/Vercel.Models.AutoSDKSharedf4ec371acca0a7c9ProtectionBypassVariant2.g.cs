
#nullable enable

namespace Vercel
{
    /// <summary>
    /// A bypass a first-party Vercel App holds for itself, when it acts as itself rather than for a user. Vercel Apps have no installation to key the bypass to, as integrations do, so the app is the owner.
    /// </summary>
    public sealed partial class AutoSDKSharedf4ec371acca0a7c9ProtectionBypassVariant2
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("appId")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string AppId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("createdAt")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double CreatedAt { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("createdBy")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string CreatedBy { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("scope")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.AutoSDKSharedf4ec371acca0a7c9ProtectionBypassVariant2ScopeJsonConverter))]
        public global::Vercel.AutoSDKSharedf4ec371acca0a7c9ProtectionBypassVariant2Scope Scope { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoSDKSharedf4ec371acca0a7c9ProtectionBypassVariant2" /> class.
        /// </summary>
        /// <param name="appId"></param>
        /// <param name="createdAt"></param>
        /// <param name="createdBy"></param>
        /// <param name="scope"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AutoSDKSharedf4ec371acca0a7c9ProtectionBypassVariant2(
            string appId,
            double createdAt,
            string createdBy,
            global::Vercel.AutoSDKSharedf4ec371acca0a7c9ProtectionBypassVariant2Scope scope)
        {
            this.AppId = appId ?? throw new global::System.ArgumentNullException(nameof(appId));
            this.CreatedAt = createdAt;
            this.CreatedBy = createdBy ?? throw new global::System.ArgumentNullException(nameof(createdBy));
            this.Scope = scope;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoSDKSharedf4ec371acca0a7c9ProtectionBypassVariant2" /> class.
        /// </summary>
        public AutoSDKSharedf4ec371acca0a7c9ProtectionBypassVariant2()
        {
        }

    }
}