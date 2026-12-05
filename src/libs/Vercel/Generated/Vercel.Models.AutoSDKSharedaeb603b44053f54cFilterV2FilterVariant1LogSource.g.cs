
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKSharedaeb603b44053f54cFilterV2FilterVariant1LogSource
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
    public static class AutoSDKSharedaeb603b44053f54cFilterV2FilterVariant1LogSourceExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedaeb603b44053f54cFilterV2FilterVariant1LogSource value)
        {
            return value switch
            {
                AutoSDKSharedaeb603b44053f54cFilterV2FilterVariant1LogSource.Build => "build",
                AutoSDKSharedaeb603b44053f54cFilterV2FilterVariant1LogSource.Edge => "edge",
                AutoSDKSharedaeb603b44053f54cFilterV2FilterVariant1LogSource.External => "external",
                AutoSDKSharedaeb603b44053f54cFilterV2FilterVariant1LogSource.Firewall => "firewall",
                AutoSDKSharedaeb603b44053f54cFilterV2FilterVariant1LogSource.Lambda => "lambda",
                AutoSDKSharedaeb603b44053f54cFilterV2FilterVariant1LogSource.Redirect => "redirect",
                AutoSDKSharedaeb603b44053f54cFilterV2FilterVariant1LogSource.Static => "static",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedaeb603b44053f54cFilterV2FilterVariant1LogSource? ToEnum(string value)
        {
            return value switch
            {
                "build" => AutoSDKSharedaeb603b44053f54cFilterV2FilterVariant1LogSource.Build,
                "edge" => AutoSDKSharedaeb603b44053f54cFilterV2FilterVariant1LogSource.Edge,
                "external" => AutoSDKSharedaeb603b44053f54cFilterV2FilterVariant1LogSource.External,
                "firewall" => AutoSDKSharedaeb603b44053f54cFilterV2FilterVariant1LogSource.Firewall,
                "lambda" => AutoSDKSharedaeb603b44053f54cFilterV2FilterVariant1LogSource.Lambda,
                "redirect" => AutoSDKSharedaeb603b44053f54cFilterV2FilterVariant1LogSource.Redirect,
                "static" => AutoSDKSharedaeb603b44053f54cFilterV2FilterVariant1LogSource.Static,
                _ => null,
            };
        }
    }
}