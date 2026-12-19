
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKSharedf4ec371acca0a7c9EnvItemTargetItem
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
    public static class AutoSDKSharedf4ec371acca0a7c9EnvItemTargetItemExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedf4ec371acca0a7c9EnvItemTargetItem value)
        {
            return value switch
            {
                AutoSDKSharedf4ec371acca0a7c9EnvItemTargetItem.Development => "development",
                AutoSDKSharedf4ec371acca0a7c9EnvItemTargetItem.Preview => "preview",
                AutoSDKSharedf4ec371acca0a7c9EnvItemTargetItem.Production => "production",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedf4ec371acca0a7c9EnvItemTargetItem? ToEnum(string value)
        {
            return value switch
            {
                "development" => AutoSDKSharedf4ec371acca0a7c9EnvItemTargetItem.Development,
                "preview" => AutoSDKSharedf4ec371acca0a7c9EnvItemTargetItem.Preview,
                "production" => AutoSDKSharedf4ec371acca0a7c9EnvItemTargetItem.Production,
                _ => null,
            };
        }
    }
}