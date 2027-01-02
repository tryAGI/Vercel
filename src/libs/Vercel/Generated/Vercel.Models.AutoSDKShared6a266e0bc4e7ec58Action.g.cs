
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared6a266e0bc4e7ec58Action
    {
        /// <summary>
        ///
        /// </summary>
        RulesInsert,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKShared6a266e0bc4e7ec58ActionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared6a266e0bc4e7ec58Action value)
        {
            return value switch
            {
                AutoSDKShared6a266e0bc4e7ec58Action.RulesInsert => "rules.insert",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared6a266e0bc4e7ec58Action? ToEnum(string value)
        {
            return value switch
            {
                "rules.insert" => AutoSDKShared6a266e0bc4e7ec58Action.RulesInsert,
                _ => null,
            };
        }
    }
}