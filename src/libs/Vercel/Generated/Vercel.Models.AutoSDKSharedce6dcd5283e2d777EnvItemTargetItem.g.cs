
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKSharedce6dcd5283e2d777EnvItemTargetItem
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
    public static class AutoSDKSharedce6dcd5283e2d777EnvItemTargetItemExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedce6dcd5283e2d777EnvItemTargetItem value)
        {
            return value switch
            {
                AutoSDKSharedce6dcd5283e2d777EnvItemTargetItem.Development => "development",
                AutoSDKSharedce6dcd5283e2d777EnvItemTargetItem.Preview => "preview",
                AutoSDKSharedce6dcd5283e2d777EnvItemTargetItem.Production => "production",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedce6dcd5283e2d777EnvItemTargetItem? ToEnum(string value)
        {
            return value switch
            {
                "development" => AutoSDKSharedce6dcd5283e2d777EnvItemTargetItem.Development,
                "preview" => AutoSDKSharedce6dcd5283e2d777EnvItemTargetItem.Preview,
                "production" => AutoSDKSharedce6dcd5283e2d777EnvItemTargetItem.Production,
                _ => null,
            };
        }
    }
}