
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKSharedaeb603b44053f54cSamplingItemEnv
    {
        /// <summary>
        ///
        /// </summary>
        Preview,
        /// <summary>
        ///
        /// </summary>
        Production,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKSharedaeb603b44053f54cSamplingItemEnvExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedaeb603b44053f54cSamplingItemEnv value)
        {
            return value switch
            {
                AutoSDKSharedaeb603b44053f54cSamplingItemEnv.Preview => "preview",
                AutoSDKSharedaeb603b44053f54cSamplingItemEnv.Production => "production",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedaeb603b44053f54cSamplingItemEnv? ToEnum(string value)
        {
            return value switch
            {
                "preview" => AutoSDKSharedaeb603b44053f54cSamplingItemEnv.Preview,
                "production" => AutoSDKSharedaeb603b44053f54cSamplingItemEnv.Production,
                _ => null,
            };
        }
    }
}