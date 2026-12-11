
#nullable enable

namespace Vercel
{
    /// <summary>
    /// - team: `https://oidc.vercel.com/[team_slug]` - global: `https://oidc.vercel.com`
    /// </summary>
    public enum AutoSDKSharedf9b8a32b928ca3f1OidcTokenConfigIssuerMode
    {
        /// <summary>
        /// `https://oidc.vercel.com/[team_slug]` - global: `https://oidc.vercel.com`
        /// </summary>
        Global,
        /// <summary>
        /// `https://oidc.vercel.com/[team_slug]` - global: `https://oidc.vercel.com`
        /// </summary>
        Team,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKSharedf9b8a32b928ca3f1OidcTokenConfigIssuerModeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedf9b8a32b928ca3f1OidcTokenConfigIssuerMode value)
        {
            return value switch
            {
                AutoSDKSharedf9b8a32b928ca3f1OidcTokenConfigIssuerMode.Global => "global",
                AutoSDKSharedf9b8a32b928ca3f1OidcTokenConfigIssuerMode.Team => "team",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedf9b8a32b928ca3f1OidcTokenConfigIssuerMode? ToEnum(string value)
        {
            return value switch
            {
                "global" => AutoSDKSharedf9b8a32b928ca3f1OidcTokenConfigIssuerMode.Global,
                "team" => AutoSDKSharedf9b8a32b928ca3f1OidcTokenConfigIssuerMode.Team,
                _ => null,
            };
        }
    }
}