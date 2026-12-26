
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ImportResourceRequestCallerClaimsClaimRuleWhen
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("user_role")]
        public global::System.Collections.Generic.IList<global::Vercel.ImportResourceRequestCallerClaimsClaimRuleWhenUserRoleItem>? UserRole { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ImportResourceRequestCallerClaimsClaimRuleWhen" /> class.
        /// </summary>
        /// <param name="userRole"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ImportResourceRequestCallerClaimsClaimRuleWhen(
            global::System.Collections.Generic.IList<global::Vercel.ImportResourceRequestCallerClaimsClaimRuleWhenUserRoleItem>? userRole)
        {
            this.UserRole = userRole;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ImportResourceRequestCallerClaimsClaimRuleWhen" /> class.
        /// </summary>
        public ImportResourceRequestCallerClaimsClaimRuleWhen()
        {
        }

    }
}