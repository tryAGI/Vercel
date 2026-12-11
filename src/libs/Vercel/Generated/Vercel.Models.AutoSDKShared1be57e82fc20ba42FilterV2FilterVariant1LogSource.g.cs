
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared1be57e82fc20ba42FilterV2FilterVariant1LogSource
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
    public static class AutoSDKShared1be57e82fc20ba42FilterV2FilterVariant1LogSourceExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared1be57e82fc20ba42FilterV2FilterVariant1LogSource value)
        {
            return value switch
            {
                AutoSDKShared1be57e82fc20ba42FilterV2FilterVariant1LogSource.Build => "build",
                AutoSDKShared1be57e82fc20ba42FilterV2FilterVariant1LogSource.Edge => "edge",
                AutoSDKShared1be57e82fc20ba42FilterV2FilterVariant1LogSource.External => "external",
                AutoSDKShared1be57e82fc20ba42FilterV2FilterVariant1LogSource.Firewall => "firewall",
                AutoSDKShared1be57e82fc20ba42FilterV2FilterVariant1LogSource.Lambda => "lambda",
                AutoSDKShared1be57e82fc20ba42FilterV2FilterVariant1LogSource.Redirect => "redirect",
                AutoSDKShared1be57e82fc20ba42FilterV2FilterVariant1LogSource.Static => "static",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared1be57e82fc20ba42FilterV2FilterVariant1LogSource? ToEnum(string value)
        {
            return value switch
            {
                "build" => AutoSDKShared1be57e82fc20ba42FilterV2FilterVariant1LogSource.Build,
                "edge" => AutoSDKShared1be57e82fc20ba42FilterV2FilterVariant1LogSource.Edge,
                "external" => AutoSDKShared1be57e82fc20ba42FilterV2FilterVariant1LogSource.External,
                "firewall" => AutoSDKShared1be57e82fc20ba42FilterV2FilterVariant1LogSource.Firewall,
                "lambda" => AutoSDKShared1be57e82fc20ba42FilterV2FilterVariant1LogSource.Lambda,
                "redirect" => AutoSDKShared1be57e82fc20ba42FilterV2FilterVariant1LogSource.Redirect,
                "static" => AutoSDKShared1be57e82fc20ba42FilterV2FilterVariant1LogSource.Static,
                _ => null,
            };
        }
    }
}