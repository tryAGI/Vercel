
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared20e1917afdeedd3fLivenessProbeHttpGetScheme
    {
        /// <summary>
        ///
        /// </summary>
        Http,
        /// <summary>
        ///
        /// </summary>
        Https,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKShared20e1917afdeedd3fLivenessProbeHttpGetSchemeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared20e1917afdeedd3fLivenessProbeHttpGetScheme value)
        {
            return value switch
            {
                AutoSDKShared20e1917afdeedd3fLivenessProbeHttpGetScheme.Http => "HTTP",
                AutoSDKShared20e1917afdeedd3fLivenessProbeHttpGetScheme.Https => "HTTPS",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared20e1917afdeedd3fLivenessProbeHttpGetScheme? ToEnum(string value)
        {
            return value switch
            {
                "HTTP" => AutoSDKShared20e1917afdeedd3fLivenessProbeHttpGetScheme.Http,
                "HTTPS" => AutoSDKShared20e1917afdeedd3fLivenessProbeHttpGetScheme.Https,
                _ => null,
            };
        }
    }
}