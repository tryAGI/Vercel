
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKSharedcd253ea16218d670RoutePrefixSource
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
    public static class AutoSDKSharedcd253ea16218d670RoutePrefixSourceExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedcd253ea16218d670RoutePrefixSource value)
        {
            return value switch
            {
                AutoSDKSharedcd253ea16218d670RoutePrefixSource.Configured => "configured",
                AutoSDKSharedcd253ea16218d670RoutePrefixSource.Generated => "generated",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedcd253ea16218d670RoutePrefixSource? ToEnum(string value)
        {
            return value switch
            {
                "configured" => AutoSDKSharedcd253ea16218d670RoutePrefixSource.Configured,
                "generated" => AutoSDKSharedcd253ea16218d670RoutePrefixSource.Generated,
                _ => null,
            };
        }
    }
}