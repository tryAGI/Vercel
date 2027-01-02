
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class GetIntegrationResourceResponseCallerClaimsClaimRuleWhen
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("user_role")]
        public global::System.Collections.Generic.IList<global::Vercel.GetIntegrationResourceResponseCallerClaimsClaimRuleWhenUserRoleItem>? UserRole { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetIntegrationResourceResponseCallerClaimsClaimRuleWhen" /> class.
        /// </summary>
        /// <param name="userRole"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetIntegrationResourceResponseCallerClaimsClaimRuleWhen(
            global::System.Collections.Generic.IList<global::Vercel.GetIntegrationResourceResponseCallerClaimsClaimRuleWhenUserRoleItem>? userRole)
        {
            this.UserRole = userRole;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetIntegrationResourceResponseCallerClaimsClaimRuleWhen" /> class.
        /// </summary>
        public GetIntegrationResourceResponseCallerClaimsClaimRuleWhen()
        {
        }

    }
}