
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared443e1d9f8bda4290EnvItemTargetItem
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
    public static class AutoSDKShared443e1d9f8bda4290EnvItemTargetItemExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared443e1d9f8bda4290EnvItemTargetItem value)
        {
            return value switch
            {
                AutoSDKShared443e1d9f8bda4290EnvItemTargetItem.Development => "development",
                AutoSDKShared443e1d9f8bda4290EnvItemTargetItem.Preview => "preview",
                AutoSDKShared443e1d9f8bda4290EnvItemTargetItem.Production => "production",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared443e1d9f8bda4290EnvItemTargetItem? ToEnum(string value)
        {
            return value switch
            {
                "development" => AutoSDKShared443e1d9f8bda4290EnvItemTargetItem.Development,
                "preview" => AutoSDKShared443e1d9f8bda4290EnvItemTargetItem.Preview,
                "production" => AutoSDKShared443e1d9f8bda4290EnvItemTargetItem.Production,
                _ => null,
            };
        }
    }
}