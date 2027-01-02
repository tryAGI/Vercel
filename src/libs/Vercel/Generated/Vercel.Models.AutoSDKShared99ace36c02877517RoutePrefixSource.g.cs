
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared99ace36c02877517RoutePrefixSource
    {
        /// <summary>
        ///
        /// </summary>
        Configured,
        /// <summary>
        ///
        /// </summary>
        Generated,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKShared99ace36c02877517RoutePrefixSourceExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared99ace36c02877517RoutePrefixSource value)
        {
            return value switch
            {
                AutoSDKShared99ace36c02877517RoutePrefixSource.Configured => "configured",
                AutoSDKShared99ace36c02877517RoutePrefixSource.Generated => "generated",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared99ace36c02877517RoutePrefixSource? ToEnum(string value)
        {
            return value switch
            {
                "configured" => AutoSDKShared99ace36c02877517RoutePrefixSource.Configured,
                "generated" => AutoSDKShared99ace36c02877517RoutePrefixSource.Generated,
                _ => null,
            };
        }
    }
}