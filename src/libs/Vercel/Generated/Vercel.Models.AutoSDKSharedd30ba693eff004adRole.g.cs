
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKSharedd30ba693eff004adRole
    {
        /// <summary>
        ///
        /// </summary>
        Billing,
        /// <summary>
        ///
        /// </summary>
        Contributor,
        /// <summary>
        ///
        /// </summary>
        Developer,
        /// <summary>
        ///
        /// </summary>
        Member,
        /// <summary>
        ///
        /// </summary>
        Owner,
        /// <summary>
        ///
        /// </summary>
        Security,
        /// <summary>
        ///
        /// </summary>
        Viewer,
        /// <summary>
        ///
        /// </summary>
        ViewerForPlus,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKSharedd30ba693eff004adRoleExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedd30ba693eff004adRole value)
        {
            return value switch
            {
                AutoSDKSharedd30ba693eff004adRole.Billing => "BILLING",
                AutoSDKSharedd30ba693eff004adRole.Contributor => "CONTRIBUTOR",
                AutoSDKSharedd30ba693eff004adRole.Developer => "DEVELOPER",
                AutoSDKSharedd30ba693eff004adRole.Member => "MEMBER",
                AutoSDKSharedd30ba693eff004adRole.Owner => "OWNER",
                AutoSDKSharedd30ba693eff004adRole.Security => "SECURITY",
                AutoSDKSharedd30ba693eff004adRole.Viewer => "VIEWER",
                AutoSDKSharedd30ba693eff004adRole.ViewerForPlus => "VIEWER_FOR_PLUS",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedd30ba693eff004adRole? ToEnum(string value)
        {
            return value switch
            {
                "BILLING" => AutoSDKSharedd30ba693eff004adRole.Billing,
                "CONTRIBUTOR" => AutoSDKSharedd30ba693eff004adRole.Contributor,
                "DEVELOPER" => AutoSDKSharedd30ba693eff004adRole.Developer,
                "MEMBER" => AutoSDKSharedd30ba693eff004adRole.Member,
                "OWNER" => AutoSDKSharedd30ba693eff004adRole.Owner,
                "SECURITY" => AutoSDKSharedd30ba693eff004adRole.Security,
                "VIEWER" => AutoSDKSharedd30ba693eff004adRole.Viewer,
                "VIEWER_FOR_PLUS" => AutoSDKSharedd30ba693eff004adRole.ViewerForPlus,
                _ => null,
            };
        }
    }
}