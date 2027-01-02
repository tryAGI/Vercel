
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Event type - must be "queue/v1beta" (REQUIRED)
    /// </summary>
    public enum AutoSDKSharedce2bf95c9c6ab542Variant1Type
    {
        /// <summary>
        ///
        /// </summary>
        QueueV1beta,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKSharedce2bf95c9c6ab542Variant1TypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedce2bf95c9c6ab542Variant1Type value)
        {
            return value switch
            {
                AutoSDKSharedce2bf95c9c6ab542Variant1Type.QueueV1beta => "queue/v1beta",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedce2bf95c9c6ab542Variant1Type? ToEnum(string value)
        {
            return value switch
            {
                "queue/v1beta" => AutoSDKSharedce2bf95c9c6ab542Variant1Type.QueueV1beta,
                _ => null,
            };
        }
    }
}