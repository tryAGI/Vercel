
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKSharedd30ba693eff004adTeamRole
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
    public static class AutoSDKSharedd30ba693eff004adTeamRoleExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedd30ba693eff004adTeamRole value)
        {
            return value switch
            {
                AutoSDKSharedd30ba693eff004adTeamRole.Billing => "BILLING",
                AutoSDKSharedd30ba693eff004adTeamRole.Contributor => "CONTRIBUTOR",
                AutoSDKSharedd30ba693eff004adTeamRole.Developer => "DEVELOPER",
                AutoSDKSharedd30ba693eff004adTeamRole.Member => "MEMBER",
                AutoSDKSharedd30ba693eff004adTeamRole.Owner => "OWNER",
                AutoSDKSharedd30ba693eff004adTeamRole.Security => "SECURITY",
                AutoSDKSharedd30ba693eff004adTeamRole.Viewer => "VIEWER",
                AutoSDKSharedd30ba693eff004adTeamRole.ViewerForPlus => "VIEWER_FOR_PLUS",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedd30ba693eff004adTeamRole? ToEnum(string value)
        {
            return value switch
            {
                "BILLING" => AutoSDKSharedd30ba693eff004adTeamRole.Billing,
                "CONTRIBUTOR" => AutoSDKSharedd30ba693eff004adTeamRole.Contributor,
                "DEVELOPER" => AutoSDKSharedd30ba693eff004adTeamRole.Developer,
                "MEMBER" => AutoSDKSharedd30ba693eff004adTeamRole.Member,
                "OWNER" => AutoSDKSharedd30ba693eff004adTeamRole.Owner,
                "SECURITY" => AutoSDKSharedd30ba693eff004adTeamRole.Security,
                "VIEWER" => AutoSDKSharedd30ba693eff004adTeamRole.Viewer,
                "VIEWER_FOR_PLUS" => AutoSDKSharedd30ba693eff004adTeamRole.ViewerForPlus,
                _ => null,
            };
        }
    }
}