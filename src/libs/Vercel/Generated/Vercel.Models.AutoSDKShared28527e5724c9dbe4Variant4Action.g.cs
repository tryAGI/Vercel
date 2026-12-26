
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared28527e5724c9dbe4Variant4Action
    {
        /// <summary>
        ///
        /// </summary>
        RulesetsPriority,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKShared28527e5724c9dbe4Variant4ActionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared28527e5724c9dbe4Variant4Action value)
        {
            return value switch
            {
                AutoSDKShared28527e5724c9dbe4Variant4Action.RulesetsPriority => "rulesets.priority",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared28527e5724c9dbe4Variant4Action? ToEnum(string value)
        {
            return value switch
            {
                "rulesets.priority" => AutoSDKShared28527e5724c9dbe4Variant4Action.RulesetsPriority,
                _ => null,
            };
        }
    }
}