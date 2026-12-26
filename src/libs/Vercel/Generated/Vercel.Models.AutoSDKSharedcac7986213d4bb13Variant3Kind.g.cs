
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKSharedcac7986213d4bb13Variant3Kind
    {
        /// <summary>
        ///
        /// </summary>
        ConnectSrc,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKSharedcac7986213d4bb13Variant3KindExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedcac7986213d4bb13Variant3Kind value)
        {
            return value switch
            {
                AutoSDKSharedcac7986213d4bb13Variant3Kind.ConnectSrc => "connectSrc",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedcac7986213d4bb13Variant3Kind? ToEnum(string value)
        {
            return value switch
            {
                "connectSrc" => AutoSDKSharedcac7986213d4bb13Variant3Kind.ConnectSrc,
                _ => null,
            };
        }
    }
}