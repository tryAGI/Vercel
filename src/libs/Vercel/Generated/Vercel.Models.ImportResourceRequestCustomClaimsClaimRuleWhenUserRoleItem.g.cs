
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum ImportResourceRequestCustomClaimsClaimRuleWhenUserRoleItem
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
    public static class ImportResourceRequestCustomClaimsClaimRuleWhenUserRoleItemExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ImportResourceRequestCustomClaimsClaimRuleWhenUserRoleItem value)
        {
            return value switch
            {
                ImportResourceRequestCustomClaimsClaimRuleWhenUserRoleItem.Admin => "ADMIN",
                ImportResourceRequestCustomClaimsClaimRuleWhenUserRoleItem.User => "USER",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ImportResourceRequestCustomClaimsClaimRuleWhenUserRoleItem? ToEnum(string value)
        {
            return value switch
            {
                "ADMIN" => ImportResourceRequestCustomClaimsClaimRuleWhenUserRoleItem.Admin,
                "USER" => ImportResourceRequestCustomClaimsClaimRuleWhenUserRoleItem.User,
                _ => null,
            };
        }
    }
}