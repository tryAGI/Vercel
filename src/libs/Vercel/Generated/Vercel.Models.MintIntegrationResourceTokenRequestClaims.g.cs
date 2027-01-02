
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Claims to set on the token, by name. Only when minting with a user token, and only the claims the resource lets callers set. [Standard claims](https://vercel.com/docs/integrations/create-integration/oidc-resource-tokens/claims#standard-claims) cannot be set.
    /// </summary>
    public sealed partial class MintIntegrationResourceTokenRequestClaims
    {

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

    }
}