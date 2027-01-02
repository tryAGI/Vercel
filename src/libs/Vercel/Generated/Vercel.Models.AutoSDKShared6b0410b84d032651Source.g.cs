
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared6b0410b84d032651Source
    {
        /// <summary>
        ///
        /// </summary>
        AutoImported,
        /// <summary>
        ///
        /// </summary>
        Crawler,
        /// <summary>
        ///
        /// </summary>
        CspReport,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKShared6b0410b84d032651SourceExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared6b0410b84d032651Source value)
        {
            return value switch
            {
                AutoSDKShared6b0410b84d032651Source.AutoImported => "auto-imported",
                AutoSDKShared6b0410b84d032651Source.Crawler => "crawler",
                AutoSDKShared6b0410b84d032651Source.CspReport => "csp-report",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared6b0410b84d032651Source? ToEnum(string value)
        {
            return value switch
            {
                "auto-imported" => AutoSDKShared6b0410b84d032651Source.AutoImported,
                "crawler" => AutoSDKShared6b0410b84d032651Source.Crawler,
                "csp-report" => AutoSDKShared6b0410b84d032651Source.CspReport,
                _ => null,
            };
        }
    }
}