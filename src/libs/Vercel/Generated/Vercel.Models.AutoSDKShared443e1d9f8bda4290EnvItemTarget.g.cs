
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared443e1d9f8bda4290EnvItemTarget
    {
        /// <summary>
        ///
        /// </summary>
        Development,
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
    public static class AutoSDKShared443e1d9f8bda4290EnvItemTargetExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared443e1d9f8bda4290EnvItemTarget value)
        {
            return value switch
            {
                AutoSDKShared443e1d9f8bda4290EnvItemTarget.Development => "development",
                AutoSDKShared443e1d9f8bda4290EnvItemTarget.Preview => "preview",
                AutoSDKShared443e1d9f8bda4290EnvItemTarget.Production => "production",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared443e1d9f8bda4290EnvItemTarget? ToEnum(string value)
        {
            return value switch
            {
                "development" => AutoSDKShared443e1d9f8bda4290EnvItemTarget.Development,
                "preview" => AutoSDKShared443e1d9f8bda4290EnvItemTarget.Preview,
                "production" => AutoSDKShared443e1d9f8bda4290EnvItemTarget.Production,
                _ => null,
            };
        }
    }
}