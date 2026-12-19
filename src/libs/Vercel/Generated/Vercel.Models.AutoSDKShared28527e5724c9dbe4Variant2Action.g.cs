
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared28527e5724c9dbe4Variant2Action
    {
        /// <summary>
        ///
        /// </summary>
        RulesetsUpdate,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKShared28527e5724c9dbe4Variant2ActionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared28527e5724c9dbe4Variant2Action value)
        {
            return value switch
            {
                AutoSDKShared28527e5724c9dbe4Variant2Action.RulesetsUpdate => "rulesets.update",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared28527e5724c9dbe4Variant2Action? ToEnum(string value)
        {
            return value switch
            {
                "rulesets.update" => AutoSDKShared28527e5724c9dbe4Variant2Action.RulesetsUpdate,
                _ => null,
            };
        }
    }
}