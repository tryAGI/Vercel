
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKSharedcac7986213d4bb13Variant2Kind
    {
        /// <summary>
        ///
        /// </summary>
        Header,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKSharedcac7986213d4bb13Variant2KindExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedcac7986213d4bb13Variant2Kind value)
        {
            return value switch
            {
                AutoSDKSharedcac7986213d4bb13Variant2Kind.Header => "header",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedcac7986213d4bb13Variant2Kind? ToEnum(string value)
        {
            return value switch
            {
                "header" => AutoSDKSharedcac7986213d4bb13Variant2Kind.Header,
                _ => null,
            };
        }
    }
}