
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared1be57e82fc20ba42SamplingItemEnv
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
    public static class AutoSDKShared1be57e82fc20ba42SamplingItemEnvExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared1be57e82fc20ba42SamplingItemEnv value)
        {
            return value switch
            {
                AutoSDKShared1be57e82fc20ba42SamplingItemEnv.Preview => "preview",
                AutoSDKShared1be57e82fc20ba42SamplingItemEnv.Production => "production",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared1be57e82fc20ba42SamplingItemEnv? ToEnum(string value)
        {
            return value switch
            {
                "preview" => AutoSDKShared1be57e82fc20ba42SamplingItemEnv.Preview,
                "production" => AutoSDKShared1be57e82fc20ba42SamplingItemEnv.Production,
                _ => null,
            };
        }
    }
}