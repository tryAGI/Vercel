
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKSharedbfbe704ae2498be6FilterV2FilterVariant1LogSource
    {
        /// <summary>
        ///
        /// </summary>
        Build,
        /// <summary>
        ///
        /// </summary>
        Edge,
        /// <summary>
        ///
        /// </summary>
        External,
        /// <summary>
        ///
        /// </summary>
        Firewall,
        /// <summary>
        ///
        /// </summary>
        Lambda,
        /// <summary>
        ///
        /// </summary>
        Redirect,
        /// <summary>
        ///
        /// </summary>
        Static,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKSharedbfbe704ae2498be6FilterV2FilterVariant1LogSourceExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedbfbe704ae2498be6FilterV2FilterVariant1LogSource value)
        {
            return value switch
            {
                AutoSDKSharedbfbe704ae2498be6FilterV2FilterVariant1LogSource.Build => "build",
                AutoSDKSharedbfbe704ae2498be6FilterV2FilterVariant1LogSource.Edge => "edge",
                AutoSDKSharedbfbe704ae2498be6FilterV2FilterVariant1LogSource.External => "external",
                AutoSDKSharedbfbe704ae2498be6FilterV2FilterVariant1LogSource.Firewall => "firewall",
                AutoSDKSharedbfbe704ae2498be6FilterV2FilterVariant1LogSource.Lambda => "lambda",
                AutoSDKSharedbfbe704ae2498be6FilterV2FilterVariant1LogSource.Redirect => "redirect",
                AutoSDKSharedbfbe704ae2498be6FilterV2FilterVariant1LogSource.Static => "static",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedbfbe704ae2498be6FilterV2FilterVariant1LogSource? ToEnum(string value)
        {
            return value switch
            {
                "build" => AutoSDKSharedbfbe704ae2498be6FilterV2FilterVariant1LogSource.Build,
                "edge" => AutoSDKSharedbfbe704ae2498be6FilterV2FilterVariant1LogSource.Edge,
                "external" => AutoSDKSharedbfbe704ae2498be6FilterV2FilterVariant1LogSource.External,
                "firewall" => AutoSDKSharedbfbe704ae2498be6FilterV2FilterVariant1LogSource.Firewall,
                "lambda" => AutoSDKSharedbfbe704ae2498be6FilterV2FilterVariant1LogSource.Lambda,
                "redirect" => AutoSDKSharedbfbe704ae2498be6FilterV2FilterVariant1LogSource.Redirect,
                "static" => AutoSDKSharedbfbe704ae2498be6FilterV2FilterVariant1LogSource.Static,
                _ => null,
            };
        }
    }
}