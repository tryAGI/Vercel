
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Event type - must be "queue/v1" (REQUIRED)
    /// </summary>
    public enum AutoSDKSharedce2bf95c9c6ab542Variant4Type
    {
        /// <summary>
        ///
        /// </summary>
        QueueV1,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKSharedce2bf95c9c6ab542Variant4TypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedce2bf95c9c6ab542Variant4Type value)
        {
            return value switch
            {
                AutoSDKSharedce2bf95c9c6ab542Variant4Type.QueueV1 => "queue/v1",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedce2bf95c9c6ab542Variant4Type? ToEnum(string value)
        {
            return value switch
            {
                "queue/v1" => AutoSDKSharedce2bf95c9c6ab542Variant4Type.QueueV1,
                _ => null,
            };
        }
    }
}