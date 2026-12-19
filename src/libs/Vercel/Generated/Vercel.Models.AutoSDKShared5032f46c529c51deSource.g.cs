
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared5032f46c529c51deSource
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
    public static class AutoSDKShared5032f46c529c51deSourceExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared5032f46c529c51deSource value)
        {
            return value switch
            {
                AutoSDKShared5032f46c529c51deSource.AutoImported => "auto-imported",
                AutoSDKShared5032f46c529c51deSource.Crawler => "crawler",
                AutoSDKShared5032f46c529c51deSource.CspReport => "csp-report",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared5032f46c529c51deSource? ToEnum(string value)
        {
            return value switch
            {
                "auto-imported" => AutoSDKShared5032f46c529c51deSource.AutoImported,
                "crawler" => AutoSDKShared5032f46c529c51deSource.Crawler,
                "csp-report" => AutoSDKShared5032f46c529c51deSource.CspReport,
                _ => null,
            };
        }
    }
}