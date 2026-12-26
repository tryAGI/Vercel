
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShareddee6bee196956e41FilterV2FilterVariant1LogSource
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
    public static class AutoSDKShareddee6bee196956e41FilterV2FilterVariant1LogSourceExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShareddee6bee196956e41FilterV2FilterVariant1LogSource value)
        {
            return value switch
            {
                AutoSDKShareddee6bee196956e41FilterV2FilterVariant1LogSource.Build => "build",
                AutoSDKShareddee6bee196956e41FilterV2FilterVariant1LogSource.Edge => "edge",
                AutoSDKShareddee6bee196956e41FilterV2FilterVariant1LogSource.External => "external",
                AutoSDKShareddee6bee196956e41FilterV2FilterVariant1LogSource.Firewall => "firewall",
                AutoSDKShareddee6bee196956e41FilterV2FilterVariant1LogSource.Lambda => "lambda",
                AutoSDKShareddee6bee196956e41FilterV2FilterVariant1LogSource.Redirect => "redirect",
                AutoSDKShareddee6bee196956e41FilterV2FilterVariant1LogSource.Static => "static",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShareddee6bee196956e41FilterV2FilterVariant1LogSource? ToEnum(string value)
        {
            return value switch
            {
                "build" => AutoSDKShareddee6bee196956e41FilterV2FilterVariant1LogSource.Build,
                "edge" => AutoSDKShareddee6bee196956e41FilterV2FilterVariant1LogSource.Edge,
                "external" => AutoSDKShareddee6bee196956e41FilterV2FilterVariant1LogSource.External,
                "firewall" => AutoSDKShareddee6bee196956e41FilterV2FilterVariant1LogSource.Firewall,
                "lambda" => AutoSDKShareddee6bee196956e41FilterV2FilterVariant1LogSource.Lambda,
                "redirect" => AutoSDKShareddee6bee196956e41FilterV2FilterVariant1LogSource.Redirect,
                "static" => AutoSDKShareddee6bee196956e41FilterV2FilterVariant1LogSource.Static,
                _ => null,
            };
        }
    }
}