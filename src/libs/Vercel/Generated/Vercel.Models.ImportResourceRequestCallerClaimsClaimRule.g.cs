
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ImportResourceRequestCallerClaimsClaimRule
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("when")]
        public global::Vercel.ImportResourceRequestCallerClaimsClaimRuleWhen? When { get; set; }

        /// <summary>
        /// Names of the claims a caller may set when the rule applies. [Standard claims](https://vercel.com/docs/integrations/create-integration/oidc-resource-tokens/claims#standard-claims) cannot be allowed.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("allowedClaims")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> AllowedClaims { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ImportResourceRequestCallerClaimsClaimRule" /> class.
        /// </summary>
        /// <param name="allowedClaims">
        /// Names of the claims a caller may set when the rule applies. [Standard claims](https://vercel.com/docs/integrations/create-integration/oidc-resource-tokens/claims#standard-claims) cannot be allowed.
        /// </param>
        /// <param name="when"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ImportResourceRequestCallerClaimsClaimRule(
            global::System.Collections.Generic.IList<string> allowedClaims,
            global::Vercel.ImportResourceRequestCallerClaimsClaimRuleWhen? when)
        {
            this.When = when;
            this.AllowedClaims = allowedClaims ?? throw new global::System.ArgumentNullException(nameof(allowedClaims));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ImportResourceRequestCallerClaimsClaimRule" /> class.
        /// </summary>
        public ImportResourceRequestCallerClaimsClaimRule()
        {
        }

    }
}