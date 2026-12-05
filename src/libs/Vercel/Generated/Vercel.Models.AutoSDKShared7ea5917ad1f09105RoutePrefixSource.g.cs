
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared7ea5917ad1f09105RoutePrefixSource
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
    public static class AutoSDKShared7ea5917ad1f09105RoutePrefixSourceExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared7ea5917ad1f09105RoutePrefixSource value)
        {
            return value switch
            {
                AutoSDKShared7ea5917ad1f09105RoutePrefixSource.Configured => "configured",
                AutoSDKShared7ea5917ad1f09105RoutePrefixSource.Generated => "generated",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared7ea5917ad1f09105RoutePrefixSource? ToEnum(string value)
        {
            return value switch
            {
                "configured" => AutoSDKShared7ea5917ad1f09105RoutePrefixSource.Configured,
                "generated" => AutoSDKShared7ea5917ad1f09105RoutePrefixSource.Generated,
                _ => null,
            };
        }
    }
}