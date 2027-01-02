
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared0c7df64a7057fe00TriggerVariant3Type
    {
        /// <summary>
        ///
        /// </summary>
        ScheduleV1beta,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKShared0c7df64a7057fe00TriggerVariant3TypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared0c7df64a7057fe00TriggerVariant3Type value)
        {
            return value switch
            {
                AutoSDKShared0c7df64a7057fe00TriggerVariant3Type.ScheduleV1beta => "schedule/v1beta",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared0c7df64a7057fe00TriggerVariant3Type? ToEnum(string value)
        {
            return value switch
            {
                "schedule/v1beta" => AutoSDKShared0c7df64a7057fe00TriggerVariant3Type.ScheduleV1beta,
                _ => null,
            };
        }
    }
}