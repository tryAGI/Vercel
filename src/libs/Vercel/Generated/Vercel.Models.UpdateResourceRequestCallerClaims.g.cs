
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Claims that can be set when minting a resource token with a user token. A claim set by the caller replaces the value given by custom claims. Never applies to tokens minted with a deployment or project OIDC token.
    /// </summary>
    public sealed partial class UpdateResourceRequestCallerClaims
    {
        /// <summary>
        /// Rules that decide which claims a team member can set. A team member can set a claim when a rule names it and either has no `when` or has a `when.user_role` that includes the team member's role on the installation.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("claimRules")]
        public global::System.Collections.Generic.IList<global::Vercel.UpdateResourceRequestCallerClaimsClaimRule>? ClaimRules { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateResourceRequestCallerClaims" /> class.
        /// </summary>
        /// <param name="claimRules">
        /// Rules that decide which claims a team member can set. A team member can set a claim when a rule names it and either has no `when` or has a `when.user_role` that includes the team member's role on the installation.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UpdateResourceRequestCallerClaims(
            global::System.Collections.Generic.IList<global::Vercel.UpdateResourceRequestCallerClaimsClaimRule>? claimRules)
        {
            this.ClaimRules = claimRules;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateResourceRequestCallerClaims" /> class.
        /// </summary>
        public UpdateResourceRequestCallerClaims()
        {
        }

    }
}