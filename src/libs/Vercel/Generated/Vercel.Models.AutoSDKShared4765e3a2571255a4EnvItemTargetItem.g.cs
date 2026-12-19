
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared4765e3a2571255a4EnvItemTargetItem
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
    public static class AutoSDKShared4765e3a2571255a4EnvItemTargetItemExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared4765e3a2571255a4EnvItemTargetItem value)
        {
            return value switch
            {
                AutoSDKShared4765e3a2571255a4EnvItemTargetItem.Development => "development",
                AutoSDKShared4765e3a2571255a4EnvItemTargetItem.Preview => "preview",
                AutoSDKShared4765e3a2571255a4EnvItemTargetItem.Production => "production",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared4765e3a2571255a4EnvItemTargetItem? ToEnum(string value)
        {
            return value switch
            {
                "development" => AutoSDKShared4765e3a2571255a4EnvItemTargetItem.Development,
                "preview" => AutoSDKShared4765e3a2571255a4EnvItemTargetItem.Preview,
                "production" => AutoSDKShared4765e3a2571255a4EnvItemTargetItem.Production,
                _ => null,
            };
        }
    }
}