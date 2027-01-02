
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum UpdateResourceRequestCustomClaimsClaimRuleWhenUserRoleItem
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
    public static class UpdateResourceRequestCustomClaimsClaimRuleWhenUserRoleItemExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this UpdateResourceRequestCustomClaimsClaimRuleWhenUserRoleItem value)
        {
            return value switch
            {
                UpdateResourceRequestCustomClaimsClaimRuleWhenUserRoleItem.Admin => "ADMIN",
                UpdateResourceRequestCustomClaimsClaimRuleWhenUserRoleItem.User => "USER",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static UpdateResourceRequestCustomClaimsClaimRuleWhenUserRoleItem? ToEnum(string value)
        {
            return value switch
            {
                "ADMIN" => UpdateResourceRequestCustomClaimsClaimRuleWhenUserRoleItem.Admin,
                "USER" => UpdateResourceRequestCustomClaimsClaimRuleWhenUserRoleItem.User,
                _ => null,
            };
        }
    }
}