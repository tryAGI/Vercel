
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared0c7df64a7057fe00ExperimentalTriggerVariant1Type
    {
        /// <summary>
        ///
        /// </summary>
        QueueV1beta,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKShared0c7df64a7057fe00ExperimentalTriggerVariant1TypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared0c7df64a7057fe00ExperimentalTriggerVariant1Type value)
        {
            return value switch
            {
                AutoSDKShared0c7df64a7057fe00ExperimentalTriggerVariant1Type.QueueV1beta => "queue/v1beta",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared0c7df64a7057fe00ExperimentalTriggerVariant1Type? ToEnum(string value)
        {
            return value switch
            {
                "queue/v1beta" => AutoSDKShared0c7df64a7057fe00ExperimentalTriggerVariant1Type.QueueV1beta,
                _ => null,
            };
        }
    }
}