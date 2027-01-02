
#nullable enable

namespace Vercel
{
    /// <summary>
    /// The build ran on a fixed machine. Drives billing.
    /// </summary>
    public enum AutoSDKShared5f5e5435cf9a15a0Variant2MachineSelectionType
    {
        /// <summary>
        ///
        /// </summary>
        Fixed,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKShared5f5e5435cf9a15a0Variant2MachineSelectionTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared5f5e5435cf9a15a0Variant2MachineSelectionType value)
        {
            return value switch
            {
                AutoSDKShared5f5e5435cf9a15a0Variant2MachineSelectionType.Fixed => "fixed",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared5f5e5435cf9a15a0Variant2MachineSelectionType? ToEnum(string value)
        {
            return value switch
            {
                "fixed" => AutoSDKShared5f5e5435cf9a15a0Variant2MachineSelectionType.Fixed,
                _ => null,
            };
        }
    }
}