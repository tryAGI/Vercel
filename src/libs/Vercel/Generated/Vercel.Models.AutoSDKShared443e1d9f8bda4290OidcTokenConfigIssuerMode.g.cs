
#nullable enable

namespace Vercel
{
    /// <summary>
    /// - team: `https://oidc.vercel.com/[team_slug]` - global: `https://oidc.vercel.com`
    /// </summary>
    public enum AutoSDKShared443e1d9f8bda4290OidcTokenConfigIssuerMode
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
    public static class AutoSDKShared443e1d9f8bda4290OidcTokenConfigIssuerModeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared443e1d9f8bda4290OidcTokenConfigIssuerMode value)
        {
            return value switch
            {
                AutoSDKShared443e1d9f8bda4290OidcTokenConfigIssuerMode.Global => "global",
                AutoSDKShared443e1d9f8bda4290OidcTokenConfigIssuerMode.Team => "team",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared443e1d9f8bda4290OidcTokenConfigIssuerMode? ToEnum(string value)
        {
            return value switch
            {
                "global" => AutoSDKShared443e1d9f8bda4290OidcTokenConfigIssuerMode.Global,
                "team" => AutoSDKShared443e1d9f8bda4290OidcTokenConfigIssuerMode.Team,
                _ => null,
            };
        }
    }
}