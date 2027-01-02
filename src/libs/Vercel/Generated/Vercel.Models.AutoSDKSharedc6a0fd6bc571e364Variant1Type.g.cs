
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Event type - must be "queue/v1beta" (REQUIRED)
    /// </summary>
    public enum AutoSDKSharedc6a0fd6bc571e364Variant1Type
    {
        /// <summary>
        ///
        /// </summary>
        QueueV1beta,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKSharedc6a0fd6bc571e364Variant1TypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedc6a0fd6bc571e364Variant1Type value)
        {
            return value switch
            {
                AutoSDKSharedc6a0fd6bc571e364Variant1Type.QueueV1beta => "queue/v1beta",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedc6a0fd6bc571e364Variant1Type? ToEnum(string value)
        {
            return value switch
            {
                "queue/v1beta" => AutoSDKSharedc6a0fd6bc571e364Variant1Type.QueueV1beta,
                _ => null,
            };
        }
    }
}