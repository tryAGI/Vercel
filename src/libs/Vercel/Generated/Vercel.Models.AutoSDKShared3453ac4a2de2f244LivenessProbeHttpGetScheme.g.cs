
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared3453ac4a2de2f244LivenessProbeHttpGetScheme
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
    public static class AutoSDKShared3453ac4a2de2f244LivenessProbeHttpGetSchemeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared3453ac4a2de2f244LivenessProbeHttpGetScheme value)
        {
            return value switch
            {
                AutoSDKShared3453ac4a2de2f244LivenessProbeHttpGetScheme.Http => "HTTP",
                AutoSDKShared3453ac4a2de2f244LivenessProbeHttpGetScheme.Https => "HTTPS",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared3453ac4a2de2f244LivenessProbeHttpGetScheme? ToEnum(string value)
        {
            return value switch
            {
                "HTTP" => AutoSDKShared3453ac4a2de2f244LivenessProbeHttpGetScheme.Http,
                "HTTPS" => AutoSDKShared3453ac4a2de2f244LivenessProbeHttpGetScheme.Https,
                _ => null,
            };
        }
    }
}