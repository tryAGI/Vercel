
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared28527e5724c9dbe4Variant15Action
    {
        /// <summary>
        ///
        /// </summary>
        IpInsert,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKShared28527e5724c9dbe4Variant15ActionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared28527e5724c9dbe4Variant15Action value)
        {
            return value switch
            {
                AutoSDKShared28527e5724c9dbe4Variant15Action.IpInsert => "ip.insert",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared28527e5724c9dbe4Variant15Action? ToEnum(string value)
        {
            return value switch
            {
                "ip.insert" => AutoSDKShared28527e5724c9dbe4Variant15Action.IpInsert,
                _ => null,
            };
        }
    }
}