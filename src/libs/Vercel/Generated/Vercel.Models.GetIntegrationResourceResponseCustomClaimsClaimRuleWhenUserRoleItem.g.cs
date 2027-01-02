
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum GetIntegrationResourceResponseCustomClaimsClaimRuleWhenUserRoleItem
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
    public static class GetIntegrationResourceResponseCustomClaimsClaimRuleWhenUserRoleItemExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetIntegrationResourceResponseCustomClaimsClaimRuleWhenUserRoleItem value)
        {
            return value switch
            {
                GetIntegrationResourceResponseCustomClaimsClaimRuleWhenUserRoleItem.Admin => "ADMIN",
                GetIntegrationResourceResponseCustomClaimsClaimRuleWhenUserRoleItem.User => "USER",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetIntegrationResourceResponseCustomClaimsClaimRuleWhenUserRoleItem? ToEnum(string value)
        {
            return value switch
            {
                "ADMIN" => GetIntegrationResourceResponseCustomClaimsClaimRuleWhenUserRoleItem.Admin,
                "USER" => GetIntegrationResourceResponseCustomClaimsClaimRuleWhenUserRoleItem.User,
                _ => null,
            };
        }
    }
}