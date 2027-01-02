
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Event type - must be "queue/v1" (REQUIRED)
    /// </summary>
    public enum AutoSDKSharedc6a0fd6bc571e364Variant4Type
    {
        /// <summary>
        ///
        /// </summary>
        QueueV1,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKSharedc6a0fd6bc571e364Variant4TypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedc6a0fd6bc571e364Variant4Type value)
        {
            return value switch
            {
                AutoSDKSharedc6a0fd6bc571e364Variant4Type.QueueV1 => "queue/v1",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedc6a0fd6bc571e364Variant4Type? ToEnum(string value)
        {
            return value switch
            {
                "queue/v1" => AutoSDKSharedc6a0fd6bc571e364Variant4Type.QueueV1,
                _ => null,
            };
        }
    }
}