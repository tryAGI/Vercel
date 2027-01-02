
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum ImportResourceRequestCallerClaimsClaimRuleWhenUserRoleItem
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
    public static class ImportResourceRequestCallerClaimsClaimRuleWhenUserRoleItemExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ImportResourceRequestCallerClaimsClaimRuleWhenUserRoleItem value)
        {
            return value switch
            {
                ImportResourceRequestCallerClaimsClaimRuleWhenUserRoleItem.Admin => "ADMIN",
                ImportResourceRequestCallerClaimsClaimRuleWhenUserRoleItem.User => "USER",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ImportResourceRequestCallerClaimsClaimRuleWhenUserRoleItem? ToEnum(string value)
        {
            return value switch
            {
                "ADMIN" => ImportResourceRequestCallerClaimsClaimRuleWhenUserRoleItem.Admin,
                "USER" => ImportResourceRequestCallerClaimsClaimRuleWhenUserRoleItem.User,
                _ => null,
            };
        }
    }
}