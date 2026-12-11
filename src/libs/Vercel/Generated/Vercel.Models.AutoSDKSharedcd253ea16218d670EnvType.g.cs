
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKSharedcd253ea16218d670EnvType
    {
        /// <summary>
        ///
        /// </summary>
        ServiceRef,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKSharedcd253ea16218d670EnvTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedcd253ea16218d670EnvType value)
        {
            return value switch
            {
                AutoSDKSharedcd253ea16218d670EnvType.ServiceRef => "service-ref",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedcd253ea16218d670EnvType? ToEnum(string value)
        {
            return value switch
            {
                "service-ref" => AutoSDKSharedcd253ea16218d670EnvType.ServiceRef,
                _ => null,
            };
        }
    }
}