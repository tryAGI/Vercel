
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class GetIntegrationResourceResponseCallerClaimsClaimRule
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("allowedClaims")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> AllowedClaims { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("when")]
        public global::Vercel.GetIntegrationResourceResponseCallerClaimsClaimRuleWhen? When { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetIntegrationResourceResponseCallerClaimsClaimRule" /> class.
        /// </summary>
        /// <param name="allowedClaims"></param>
        /// <param name="when"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetIntegrationResourceResponseCallerClaimsClaimRule(
            global::System.Collections.Generic.IList<string> allowedClaims,
            global::Vercel.GetIntegrationResourceResponseCallerClaimsClaimRuleWhen? when)
        {
            this.AllowedClaims = allowedClaims ?? throw new global::System.ArgumentNullException(nameof(allowedClaims));
            this.When = when;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetIntegrationResourceResponseCallerClaimsClaimRule" /> class.
        /// </summary>
        public GetIntegrationResourceResponseCallerClaimsClaimRule()
        {
        }

    }
}