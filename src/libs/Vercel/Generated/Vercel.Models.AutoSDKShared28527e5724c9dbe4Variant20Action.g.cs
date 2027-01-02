
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared28527e5724c9dbe4Variant20Action
    {
        /// <summary>
        ///
        /// </summary>
        BotIdToggle,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKShared28527e5724c9dbe4Variant20ActionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared28527e5724c9dbe4Variant20Action value)
        {
            return value switch
            {
                AutoSDKShared28527e5724c9dbe4Variant20Action.BotIdToggle => "botId.toggle",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared28527e5724c9dbe4Variant20Action? ToEnum(string value)
        {
            return value switch
            {
                "botId.toggle" => AutoSDKShared28527e5724c9dbe4Variant20Action.BotIdToggle,
                _ => null,
            };
        }
    }
}