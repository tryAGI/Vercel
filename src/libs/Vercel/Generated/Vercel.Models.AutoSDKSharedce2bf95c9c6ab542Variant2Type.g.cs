
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Event type - must be "queue/v2beta" (REQUIRED)
    /// </summary>
    public enum AutoSDKSharedce2bf95c9c6ab542Variant2Type
    {
        /// <summary>
        ///
        /// </summary>
        QueueV2beta,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKSharedce2bf95c9c6ab542Variant2TypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedce2bf95c9c6ab542Variant2Type value)
        {
            return value switch
            {
                AutoSDKSharedce2bf95c9c6ab542Variant2Type.QueueV2beta => "queue/v2beta",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedce2bf95c9c6ab542Variant2Type? ToEnum(string value)
        {
            return value switch
            {
                "queue/v2beta" => AutoSDKSharedce2bf95c9c6ab542Variant2Type.QueueV2beta,
                _ => null,
            };
        }
    }
}