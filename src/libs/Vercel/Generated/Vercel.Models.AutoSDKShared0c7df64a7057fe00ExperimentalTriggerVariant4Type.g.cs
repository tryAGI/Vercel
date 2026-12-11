
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared0c7df64a7057fe00ExperimentalTriggerVariant4Type
    {
        /// <summary>
        ///
        /// </summary>
        QueueV1,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKShared0c7df64a7057fe00ExperimentalTriggerVariant4TypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared0c7df64a7057fe00ExperimentalTriggerVariant4Type value)
        {
            return value switch
            {
                AutoSDKShared0c7df64a7057fe00ExperimentalTriggerVariant4Type.QueueV1 => "queue/v1",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared0c7df64a7057fe00ExperimentalTriggerVariant4Type? ToEnum(string value)
        {
            return value switch
            {
                "queue/v1" => AutoSDKShared0c7df64a7057fe00ExperimentalTriggerVariant4Type.QueueV1,
                _ => null,
            };
        }
    }
}