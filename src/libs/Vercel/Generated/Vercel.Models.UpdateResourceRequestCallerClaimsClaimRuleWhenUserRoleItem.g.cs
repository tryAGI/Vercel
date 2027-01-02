
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum UpdateResourceRequestCallerClaimsClaimRuleWhenUserRoleItem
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
    public static class UpdateResourceRequestCallerClaimsClaimRuleWhenUserRoleItemExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this UpdateResourceRequestCallerClaimsClaimRuleWhenUserRoleItem value)
        {
            return value switch
            {
                UpdateResourceRequestCallerClaimsClaimRuleWhenUserRoleItem.Admin => "ADMIN",
                UpdateResourceRequestCallerClaimsClaimRuleWhenUserRoleItem.User => "USER",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static UpdateResourceRequestCallerClaimsClaimRuleWhenUserRoleItem? ToEnum(string value)
        {
            return value switch
            {
                "ADMIN" => UpdateResourceRequestCallerClaimsClaimRuleWhenUserRoleItem.Admin,
                "USER" => UpdateResourceRequestCallerClaimsClaimRuleWhenUserRoleItem.User,
                _ => null,
            };
        }
    }
}