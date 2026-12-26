
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum GetIntegrationResourceResponseCallerClaimsClaimRuleWhenUserRoleItem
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
    public static class GetIntegrationResourceResponseCallerClaimsClaimRuleWhenUserRoleItemExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetIntegrationResourceResponseCallerClaimsClaimRuleWhenUserRoleItem value)
        {
            return value switch
            {
                GetIntegrationResourceResponseCallerClaimsClaimRuleWhenUserRoleItem.Admin => "ADMIN",
                GetIntegrationResourceResponseCallerClaimsClaimRuleWhenUserRoleItem.User => "USER",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetIntegrationResourceResponseCallerClaimsClaimRuleWhenUserRoleItem? ToEnum(string value)
        {
            return value switch
            {
                "ADMIN" => GetIntegrationResourceResponseCallerClaimsClaimRuleWhenUserRoleItem.Admin,
                "USER" => GetIntegrationResourceResponseCallerClaimsClaimRuleWhenUserRoleItem.User,
                _ => null,
            };
        }
    }
}