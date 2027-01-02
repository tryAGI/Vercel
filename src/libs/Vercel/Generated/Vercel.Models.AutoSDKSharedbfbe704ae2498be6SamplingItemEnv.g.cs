
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKSharedbfbe704ae2498be6SamplingItemEnv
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
    public static class AutoSDKSharedbfbe704ae2498be6SamplingItemEnvExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedbfbe704ae2498be6SamplingItemEnv value)
        {
            return value switch
            {
                AutoSDKSharedbfbe704ae2498be6SamplingItemEnv.Preview => "preview",
                AutoSDKSharedbfbe704ae2498be6SamplingItemEnv.Production => "production",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedbfbe704ae2498be6SamplingItemEnv? ToEnum(string value)
        {
            return value switch
            {
                "preview" => AutoSDKSharedbfbe704ae2498be6SamplingItemEnv.Preview,
                "production" => AutoSDKSharedbfbe704ae2498be6SamplingItemEnv.Production,
                _ => null,
            };
        }
    }
}