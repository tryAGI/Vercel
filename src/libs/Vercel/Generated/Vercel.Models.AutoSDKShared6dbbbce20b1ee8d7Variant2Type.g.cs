
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Event type - must be "queue/v2beta" (REQUIRED)
    /// </summary>
    public enum AutoSDKShared6dbbbce20b1ee8d7Variant2Type
    {
        /// <summary>
        ///
        /// </summary>
        QueueV2beta,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKShared6dbbbce20b1ee8d7Variant2TypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared6dbbbce20b1ee8d7Variant2Type value)
        {
            return value switch
            {
                AutoSDKShared6dbbbce20b1ee8d7Variant2Type.QueueV2beta => "queue/v2beta",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared6dbbbce20b1ee8d7Variant2Type? ToEnum(string value)
        {
            return value switch
            {
                "queue/v2beta" => AutoSDKShared6dbbbce20b1ee8d7Variant2Type.QueueV2beta,
                _ => null,
            };
        }
    }
}