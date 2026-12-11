
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Event type - must be "queue/v1beta" (REQUIRED)
    /// </summary>
    public enum AutoSDKShared6dbbbce20b1ee8d7Variant1Type
    {
        /// <summary>
        ///
        /// </summary>
        QueueV1beta,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKShared6dbbbce20b1ee8d7Variant1TypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared6dbbbce20b1ee8d7Variant1Type value)
        {
            return value switch
            {
                AutoSDKShared6dbbbce20b1ee8d7Variant1Type.QueueV1beta => "queue/v1beta",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared6dbbbce20b1ee8d7Variant1Type? ToEnum(string value)
        {
            return value switch
            {
                "queue/v1beta" => AutoSDKShared6dbbbce20b1ee8d7Variant1Type.QueueV1beta,
                _ => null,
            };
        }
    }
}