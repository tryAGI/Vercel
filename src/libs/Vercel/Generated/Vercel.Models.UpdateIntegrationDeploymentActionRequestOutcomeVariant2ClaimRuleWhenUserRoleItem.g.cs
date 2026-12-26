
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum UpdateIntegrationDeploymentActionRequestOutcomeVariant2ClaimRuleWhenUserRoleItem
    {
        /// <summary>
        ///
        /// </summary>
        Admin,
        /// <summary>
        ///
        /// </summary>
        User,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class UpdateIntegrationDeploymentActionRequestOutcomeVariant2ClaimRuleWhenUserRoleItemExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this UpdateIntegrationDeploymentActionRequestOutcomeVariant2ClaimRuleWhenUserRoleItem value)
        {
            return value switch
            {
                UpdateIntegrationDeploymentActionRequestOutcomeVariant2ClaimRuleWhenUserRoleItem.Admin => "ADMIN",
                UpdateIntegrationDeploymentActionRequestOutcomeVariant2ClaimRuleWhenUserRoleItem.User => "USER",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static UpdateIntegrationDeploymentActionRequestOutcomeVariant2ClaimRuleWhenUserRoleItem? ToEnum(string value)
        {
            return value switch
            {
                "ADMIN" => UpdateIntegrationDeploymentActionRequestOutcomeVariant2ClaimRuleWhenUserRoleItem.Admin,
                "USER" => UpdateIntegrationDeploymentActionRequestOutcomeVariant2ClaimRuleWhenUserRoleItem.User,
                _ => null,
            };
        }
    }
}