
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared7d22ef7cd0f1184cAction
    {
        /// <summary>
        ///
        /// </summary>
        RulesUpdate,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKShared7d22ef7cd0f1184cActionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared7d22ef7cd0f1184cAction value)
        {
            return value switch
            {
                AutoSDKShared7d22ef7cd0f1184cAction.RulesUpdate => "rules.update",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared7d22ef7cd0f1184cAction? ToEnum(string value)
        {
            return value switch
            {
                "rules.update" => AutoSDKShared7d22ef7cd0f1184cAction.RulesUpdate,
                _ => null,
            };
        }
    }
}