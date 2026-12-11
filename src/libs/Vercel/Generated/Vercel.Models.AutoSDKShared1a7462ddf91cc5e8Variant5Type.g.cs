
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared1a7462ddf91cc5e8Variant5Type
    {
        /// <summary>
        ///
        /// </summary>
        Internal,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKShared1a7462ddf91cc5e8Variant5TypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared1a7462ddf91cc5e8Variant5Type value)
        {
            return value switch
            {
                AutoSDKShared1a7462ddf91cc5e8Variant5Type.Internal => "internal",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared1a7462ddf91cc5e8Variant5Type? ToEnum(string value)
        {
            return value switch
            {
                "internal" => AutoSDKShared1a7462ddf91cc5e8Variant5Type.Internal,
                _ => null,
            };
        }
    }
}