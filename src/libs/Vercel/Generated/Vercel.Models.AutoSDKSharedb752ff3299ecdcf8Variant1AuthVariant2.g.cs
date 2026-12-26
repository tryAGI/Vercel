
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AutoSDKSharedb752ff3299ecdcf8Variant1AuthVariant2
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Type { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("mode")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Mode { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tokenUrl")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string TokenUrl { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("audience")]
        public string? Audience { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("clientId")]
        public string? ClientId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("scope")]
        public string? Scope { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("resource")]
        public string? Resource { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("authorizationDetails")]
        public string? AuthorizationDetails { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoSDKSharedb752ff3299ecdcf8Variant1AuthVariant2" /> class.
        /// </summary>
        /// <param name="type"></param>
        /// <param name="mode"></param>
        /// <param name="tokenUrl"></param>
        /// <param name="audience"></param>
        /// <param name="clientId"></param>
        /// <param name="scope"></param>
        /// <param name="resource"></param>
        /// <param name="authorizationDetails"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AutoSDKSharedb752ff3299ecdcf8Variant1AuthVariant2(
            string type,
            string mode,
            string tokenUrl,
            string? audience,
            string? clientId,
            string? scope,
            string? resource,
            string? authorizationDetails)
        {
            this.Type = type ?? throw new global::System.ArgumentNullException(nameof(type));
            this.Mode = mode ?? throw new global::System.ArgumentNullException(nameof(mode));
            this.TokenUrl = tokenUrl ?? throw new global::System.ArgumentNullException(nameof(tokenUrl));
            this.Audience = audience;
            this.ClientId = clientId;
            this.Scope = scope;
            this.Resource = resource;
            this.AuthorizationDetails = authorizationDetails;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoSDKSharedb752ff3299ecdcf8Variant1AuthVariant2" /> class.
        /// </summary>
        public AutoSDKSharedb752ff3299ecdcf8Variant1AuthVariant2()
        {
        }

    }
}