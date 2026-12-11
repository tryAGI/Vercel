
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AutoSDKShared1a7462ddf91cc5e8Variant1AuthVariant2
    {
        /// <summary>
        /// Defaults to `https://vercel.com/&lt;ownerSlug&gt;` at delivery time.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("audience")]
        public string? Audience { get; set; }

        /// <summary>
        /// RFC 9396 authorization details, as a JSON object or array string.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("authorizationDetails")]
        public string? AuthorizationDetails { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("clientId")]
        public string? ClientId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("mode")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.AutoSDKShared1a7462ddf91cc5e8Variant1AuthVariant2ModeJsonConverter))]
        public global::Vercel.AutoSDKShared1a7462ddf91cc5e8Variant1AuthVariant2Mode Mode { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("resource")]
        public string? Resource { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("scope")]
        public string? Scope { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tokenUrl")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string TokenUrl { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.AutoSDKShared1a7462ddf91cc5e8Variant1AuthVariant2TypeJsonConverter))]
        public global::Vercel.AutoSDKShared1a7462ddf91cc5e8Variant1AuthVariant2Type Type { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoSDKShared1a7462ddf91cc5e8Variant1AuthVariant2" /> class.
        /// </summary>
        /// <param name="tokenUrl"></param>
        /// <param name="audience">
        /// Defaults to `https://vercel.com/&lt;ownerSlug&gt;` at delivery time.
        /// </param>
        /// <param name="authorizationDetails">
        /// RFC 9396 authorization details, as a JSON object or array string.
        /// </param>
        /// <param name="clientId"></param>
        /// <param name="mode"></param>
        /// <param name="resource"></param>
        /// <param name="scope"></param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AutoSDKShared1a7462ddf91cc5e8Variant1AuthVariant2(
            string tokenUrl,
            string? audience,
            string? authorizationDetails,
            string? clientId,
            global::Vercel.AutoSDKShared1a7462ddf91cc5e8Variant1AuthVariant2Mode mode,
            string? resource,
            string? scope,
            global::Vercel.AutoSDKShared1a7462ddf91cc5e8Variant1AuthVariant2Type type)
        {
            this.Audience = audience;
            this.AuthorizationDetails = authorizationDetails;
            this.ClientId = clientId;
            this.Mode = mode;
            this.Resource = resource;
            this.Scope = scope;
            this.TokenUrl = tokenUrl ?? throw new global::System.ArgumentNullException(nameof(tokenUrl));
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoSDKShared1a7462ddf91cc5e8Variant1AuthVariant2" /> class.
        /// </summary>
        public AutoSDKShared1a7462ddf91cc5e8Variant1AuthVariant2()
        {
        }

    }
}