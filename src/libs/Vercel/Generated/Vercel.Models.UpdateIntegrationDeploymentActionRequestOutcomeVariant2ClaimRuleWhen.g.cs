
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class UpdateIntegrationDeploymentActionRequestOutcomeVariant2ClaimRuleWhen
    {
        /// <summary>
        /// Applies only when the token is minted for one of these roles.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("role")]
        public global::System.Collections.Generic.IList<string>? Role { get; set; }

        /// <summary>
        /// Applies only when the token is minted for one of these environments: `production`, `preview`, `development`, or a custom environment slug. A custom environment also matches `preview`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("environment")]
        public global::System.Collections.Generic.IList<string>? Environment { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("user_role")]
        public global::System.Collections.Generic.IList<global::Vercel.UpdateIntegrationDeploymentActionRequestOutcomeVariant2ClaimRuleWhenUserRoleItem>? UserRole { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateIntegrationDeploymentActionRequestOutcomeVariant2ClaimRuleWhen" /> class.
        /// </summary>
        /// <param name="role">
        /// Applies only when the token is minted for one of these roles.
        /// </param>
        /// <param name="environment">
        /// Applies only when the token is minted for one of these environments: `production`, `preview`, `development`, or a custom environment slug. A custom environment also matches `preview`.
        /// </param>
        /// <param name="userRole"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UpdateIntegrationDeploymentActionRequestOutcomeVariant2ClaimRuleWhen(
            global::System.Collections.Generic.IList<string>? role,
            global::System.Collections.Generic.IList<string>? environment,
            global::System.Collections.Generic.IList<global::Vercel.UpdateIntegrationDeploymentActionRequestOutcomeVariant2ClaimRuleWhenUserRoleItem>? userRole)
        {
            this.Role = role;
            this.Environment = environment;
            this.UserRole = userRole;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateIntegrationDeploymentActionRequestOutcomeVariant2ClaimRuleWhen" /> class.
        /// </summary>
        public UpdateIntegrationDeploymentActionRequestOutcomeVariant2ClaimRuleWhen()
        {
        }

    }
}