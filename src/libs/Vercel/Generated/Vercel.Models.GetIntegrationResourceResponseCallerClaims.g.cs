
#nullable enable

namespace Vercel
{
    /// <summary>
    /// The rules for the claims a team member may set when minting a resource token for this resource with a user token
    /// </summary>
    public sealed partial class GetIntegrationResourceResponseCallerClaims
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("claimRules")]
        public global::System.Collections.Generic.IList<global::Vercel.GetIntegrationResourceResponseCallerClaimsClaimRule>? ClaimRules { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetIntegrationResourceResponseCallerClaims" /> class.
        /// </summary>
        /// <param name="claimRules"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetIntegrationResourceResponseCallerClaims(
            global::System.Collections.Generic.IList<global::Vercel.GetIntegrationResourceResponseCallerClaimsClaimRule>? claimRules)
        {
            this.ClaimRules = claimRules;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetIntegrationResourceResponseCallerClaims" /> class.
        /// </summary>
        public GetIntegrationResourceResponseCallerClaims()
        {
        }

    }
}