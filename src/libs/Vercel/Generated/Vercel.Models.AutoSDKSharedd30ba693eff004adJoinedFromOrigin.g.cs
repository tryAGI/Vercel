
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKSharedd30ba693eff004adJoinedFromOrigin
    {
        /// <summary>
        ///
        /// </summary>
        AccountUpdate,
        /// <summary>
        ///
        /// </summary>
        Bitbucket,
        /// <summary>
        ///
        /// </summary>
        Dsync,
        /// <summary>
        ///
        /// </summary>
        Feedback,
        /// <summary>
        ///
        /// </summary>
        Github,
        /// <summary>
        ///
        /// </summary>
        Gitlab,
        /// <summary>
        ///
        /// </summary>
        Import,
        /// <summary>
        ///
        /// </summary>
        Link,
        /// <summary>
        ///
        /// </summary>
        Mail,
        /// <summary>
        ///
        /// </summary>
        NsnbAutoApprove,
        /// <summary>
        ///
        /// </summary>
        NsnbHobbyUpgrade,
        /// <summary>
        ///
        /// </summary>
        NsnbInvite,
        /// <summary>
        ///
        /// </summary>
        NsnbRedeploy,
        /// <summary>
        ///
        /// </summary>
        NsnbRedeployAttributionCard,
        /// <summary>
        ///
        /// </summary>
        NsnbRequestAccess,
        /// <summary>
        ///
        /// </summary>
        NsnbViewerUpgrade,
        /// <summary>
        ///
        /// </summary>
        OrgAdminSync,
        /// <summary>
        ///
        /// </summary>
        OrganizationTeams,
        /// <summary>
        ///
        /// </summary>
        Saml,
        /// <summary>
        ///
        /// </summary>
        Teams,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKSharedd30ba693eff004adJoinedFromOriginExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedd30ba693eff004adJoinedFromOrigin value)
        {
            return value switch
            {
                AutoSDKSharedd30ba693eff004adJoinedFromOrigin.AccountUpdate => "account-update",
                AutoSDKSharedd30ba693eff004adJoinedFromOrigin.Bitbucket => "bitbucket",
                AutoSDKSharedd30ba693eff004adJoinedFromOrigin.Dsync => "dsync",
                AutoSDKSharedd30ba693eff004adJoinedFromOrigin.Feedback => "feedback",
                AutoSDKSharedd30ba693eff004adJoinedFromOrigin.Github => "github",
                AutoSDKSharedd30ba693eff004adJoinedFromOrigin.Gitlab => "gitlab",
                AutoSDKSharedd30ba693eff004adJoinedFromOrigin.Import => "import",
                AutoSDKSharedd30ba693eff004adJoinedFromOrigin.Link => "link",
                AutoSDKSharedd30ba693eff004adJoinedFromOrigin.Mail => "mail",
                AutoSDKSharedd30ba693eff004adJoinedFromOrigin.NsnbAutoApprove => "nsnb-auto-approve",
                AutoSDKSharedd30ba693eff004adJoinedFromOrigin.NsnbHobbyUpgrade => "nsnb-hobby-upgrade",
                AutoSDKSharedd30ba693eff004adJoinedFromOrigin.NsnbInvite => "nsnb-invite",
                AutoSDKSharedd30ba693eff004adJoinedFromOrigin.NsnbRedeploy => "nsnb-redeploy",
                AutoSDKSharedd30ba693eff004adJoinedFromOrigin.NsnbRedeployAttributionCard => "nsnb-redeploy-attribution-card",
                AutoSDKSharedd30ba693eff004adJoinedFromOrigin.NsnbRequestAccess => "nsnb-request-access",
                AutoSDKSharedd30ba693eff004adJoinedFromOrigin.NsnbViewerUpgrade => "nsnb-viewer-upgrade",
                AutoSDKSharedd30ba693eff004adJoinedFromOrigin.OrgAdminSync => "org-admin-sync",
                AutoSDKSharedd30ba693eff004adJoinedFromOrigin.OrganizationTeams => "organization-teams",
                AutoSDKSharedd30ba693eff004adJoinedFromOrigin.Saml => "saml",
                AutoSDKSharedd30ba693eff004adJoinedFromOrigin.Teams => "teams",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedd30ba693eff004adJoinedFromOrigin? ToEnum(string value)
        {
            return value switch
            {
                "account-update" => AutoSDKSharedd30ba693eff004adJoinedFromOrigin.AccountUpdate,
                "bitbucket" => AutoSDKSharedd30ba693eff004adJoinedFromOrigin.Bitbucket,
                "dsync" => AutoSDKSharedd30ba693eff004adJoinedFromOrigin.Dsync,
                "feedback" => AutoSDKSharedd30ba693eff004adJoinedFromOrigin.Feedback,
                "github" => AutoSDKSharedd30ba693eff004adJoinedFromOrigin.Github,
                "gitlab" => AutoSDKSharedd30ba693eff004adJoinedFromOrigin.Gitlab,
                "import" => AutoSDKSharedd30ba693eff004adJoinedFromOrigin.Import,
                "link" => AutoSDKSharedd30ba693eff004adJoinedFromOrigin.Link,
                "mail" => AutoSDKSharedd30ba693eff004adJoinedFromOrigin.Mail,
                "nsnb-auto-approve" => AutoSDKSharedd30ba693eff004adJoinedFromOrigin.NsnbAutoApprove,
                "nsnb-hobby-upgrade" => AutoSDKSharedd30ba693eff004adJoinedFromOrigin.NsnbHobbyUpgrade,
                "nsnb-invite" => AutoSDKSharedd30ba693eff004adJoinedFromOrigin.NsnbInvite,
                "nsnb-redeploy" => AutoSDKSharedd30ba693eff004adJoinedFromOrigin.NsnbRedeploy,
                "nsnb-redeploy-attribution-card" => AutoSDKSharedd30ba693eff004adJoinedFromOrigin.NsnbRedeployAttributionCard,
                "nsnb-request-access" => AutoSDKSharedd30ba693eff004adJoinedFromOrigin.NsnbRequestAccess,
                "nsnb-viewer-upgrade" => AutoSDKSharedd30ba693eff004adJoinedFromOrigin.NsnbViewerUpgrade,
                "org-admin-sync" => AutoSDKSharedd30ba693eff004adJoinedFromOrigin.OrgAdminSync,
                "organization-teams" => AutoSDKSharedd30ba693eff004adJoinedFromOrigin.OrganizationTeams,
                "saml" => AutoSDKSharedd30ba693eff004adJoinedFromOrigin.Saml,
                "teams" => AutoSDKSharedd30ba693eff004adJoinedFromOrigin.Teams,
                _ => null,
            };
        }
    }
}