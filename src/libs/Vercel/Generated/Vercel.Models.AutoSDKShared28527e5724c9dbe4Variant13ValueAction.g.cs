
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared28527e5724c9dbe4Variant13ValueAction
    {
        /// <summary>
        ///
        /// </summary>
        Deny,
        /// <summary>
        ///
        /// </summary>
        Log,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKShared28527e5724c9dbe4Variant13ValueActionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared28527e5724c9dbe4Variant13ValueAction value)
        {
            return value switch
            {
                AutoSDKShared28527e5724c9dbe4Variant13ValueAction.Deny => "deny",
                AutoSDKShared28527e5724c9dbe4Variant13ValueAction.Log => "log",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared28527e5724c9dbe4Variant13ValueAction? ToEnum(string value)
        {
            return value switch
            {
                "deny" => AutoSDKShared28527e5724c9dbe4Variant13ValueAction.Deny,
                "log" => AutoSDKShared28527e5724c9dbe4Variant13ValueAction.Log,
                _ => null,
            };
        }
    }
}