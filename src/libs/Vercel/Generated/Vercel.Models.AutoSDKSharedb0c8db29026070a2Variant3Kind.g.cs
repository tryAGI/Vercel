
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKSharedb0c8db29026070a2Variant3Kind
    {
        /// <summary>
        ///
        /// </summary>
        ConnectSrc,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKSharedb0c8db29026070a2Variant3KindExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedb0c8db29026070a2Variant3Kind value)
        {
            return value switch
            {
                AutoSDKSharedb0c8db29026070a2Variant3Kind.ConnectSrc => "connectSrc",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedb0c8db29026070a2Variant3Kind? ToEnum(string value)
        {
            return value switch
            {
                "connectSrc" => AutoSDKSharedb0c8db29026070a2Variant3Kind.ConnectSrc,
                _ => null,
            };
        }
    }
}