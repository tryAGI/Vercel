
#nullable enable

namespace Vercel
{
    /// <summary>
    /// The advancement type of the rolling release<br/>
    /// Example: manual-approval
    /// </summary>
    public enum AutoSDKShared75645b8f1d04c472AdvancementType
    {
        /// <summary>
        ///
        /// </summary>
        Automatic,
        /// <summary>
        ///
        /// </summary>
        ManualApproval,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKShared75645b8f1d04c472AdvancementTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared75645b8f1d04c472AdvancementType value)
        {
            return value switch
            {
                AutoSDKShared75645b8f1d04c472AdvancementType.Automatic => "automatic",
                AutoSDKShared75645b8f1d04c472AdvancementType.ManualApproval => "manual-approval",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared75645b8f1d04c472AdvancementType? ToEnum(string value)
        {
            return value switch
            {
                "automatic" => AutoSDKShared75645b8f1d04c472AdvancementType.Automatic,
                "manual-approval" => AutoSDKShared75645b8f1d04c472AdvancementType.ManualApproval,
                _ => null,
            };
        }
    }
}