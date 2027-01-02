
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class MintIntegrationResourceTokenRequest
    {
        /// <summary>
        /// Claims to set on the token, by name. Only when minting with a user token, and only the claims the resource lets callers set. [Standard claims](https://vercel.com/docs/integrations/create-integration/oidc-resource-tokens/claims#standard-claims) cannot be set.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("claims")]
        public global::System.Collections.Generic.Dictionary<string, string>? Claims { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="MintIntegrationResourceTokenRequest" /> class.
        /// </summary>
        /// <param name="claims">
        /// Claims to set on the token, by name. Only when minting with a user token, and only the claims the resource lets callers set. [Standard claims](https://vercel.com/docs/integrations/create-integration/oidc-resource-tokens/claims#standard-claims) cannot be set.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public MintIntegrationResourceTokenRequest(
            global::System.Collections.Generic.Dictionary<string, string>? claims)
        {
            this.Claims = claims;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="MintIntegrationResourceTokenRequest" /> class.
        /// </summary>
        public MintIntegrationResourceTokenRequest()
        {
        }

    }
}