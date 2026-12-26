
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared99ace36c02877517EnvType
    {
        /// <summary>
        ///
        /// </summary>
        ServiceRef,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKShared99ace36c02877517EnvTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared99ace36c02877517EnvType value)
        {
            return value switch
            {
                AutoSDKShared99ace36c02877517EnvType.ServiceRef => "service-ref",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared99ace36c02877517EnvType? ToEnum(string value)
        {
            return value switch
            {
                "service-ref" => AutoSDKShared99ace36c02877517EnvType.ServiceRef,
                _ => null,
            };
        }
    }
}