
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared28527e5724c9dbe4Variant7Action
    {
        /// <summary>
        ///
        /// </summary>
        ConditionsRemove,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKShared28527e5724c9dbe4Variant7ActionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared28527e5724c9dbe4Variant7Action value)
        {
            return value switch
            {
                AutoSDKShared28527e5724c9dbe4Variant7Action.ConditionsRemove => "conditions.remove",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared28527e5724c9dbe4Variant7Action? ToEnum(string value)
        {
            return value switch
            {
                "conditions.remove" => AutoSDKShared28527e5724c9dbe4Variant7Action.ConditionsRemove,
                _ => null,
            };
        }
    }
}