
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Event type - must be "schedule/v1beta" (REQUIRED)
    /// </summary>
    public enum AutoSDKSharedc6a0fd6bc571e364Variant3Type
    {
        /// <summary>
        ///
        /// </summary>
        ScheduleV1beta,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKSharedc6a0fd6bc571e364Variant3TypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedc6a0fd6bc571e364Variant3Type value)
        {
            return value switch
            {
                AutoSDKSharedc6a0fd6bc571e364Variant3Type.ScheduleV1beta => "schedule/v1beta",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedc6a0fd6bc571e364Variant3Type? ToEnum(string value)
        {
            return value switch
            {
                "schedule/v1beta" => AutoSDKSharedc6a0fd6bc571e364Variant3Type.ScheduleV1beta,
                _ => null,
            };
        }
    }
}