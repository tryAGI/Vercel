
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class MintIntegrationResourceTokenResponse
    {
        /// <summary>
        /// When the token expires, in milliseconds since the Unix epoch.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("expiresAt")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double ExpiresAt { get; set; }

        /// <summary>
        /// Seconds until the token expires.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("expiresIn")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double ExpiresIn { get; set; }

        /// <summary>
        /// The signed JWT to send to the resource's provider.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("token")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Token { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tokenType")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.MintIntegrationResourceTokenResponseTokenTypeJsonConverter))]
        public global::Vercel.MintIntegrationResourceTokenResponseTokenType TokenType { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="MintIntegrationResourceTokenResponse" /> class.
        /// </summary>
        /// <param name="expiresAt">
        /// When the token expires, in milliseconds since the Unix epoch.
        /// </param>
        /// <param name="expiresIn">
        /// Seconds until the token expires.
        /// </param>
        /// <param name="token">
        /// The signed JWT to send to the resource's provider.
        /// </param>
        /// <param name="tokenType"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public MintIntegrationResourceTokenResponse(
            double expiresAt,
            double expiresIn,
            string token,
            global::Vercel.MintIntegrationResourceTokenResponseTokenType tokenType)
        {
            this.ExpiresAt = expiresAt;
            this.ExpiresIn = expiresIn;
            this.Token = token ?? throw new global::System.ArgumentNullException(nameof(token));
            this.TokenType = tokenType;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="MintIntegrationResourceTokenResponse" /> class.
        /// </summary>
        public MintIntegrationResourceTokenResponse()
        {
        }

    }
}