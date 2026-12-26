
#nullable enable

namespace Vercel
{
    /// <summary>
    /// The advancement type of the rolling release<br/>
    /// Example: manual-approval
    /// </summary>
    public enum GetRollingReleaseV2ResponseVariant1RollingReleaseAdvancementType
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
    public static class GetRollingReleaseV2ResponseVariant1RollingReleaseAdvancementTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetRollingReleaseV2ResponseVariant1RollingReleaseAdvancementType value)
        {
            return value switch
            {
                GetRollingReleaseV2ResponseVariant1RollingReleaseAdvancementType.Automatic => "automatic",
                GetRollingReleaseV2ResponseVariant1RollingReleaseAdvancementType.ManualApproval => "manual-approval",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetRollingReleaseV2ResponseVariant1RollingReleaseAdvancementType? ToEnum(string value)
        {
            return value switch
            {
                "automatic" => GetRollingReleaseV2ResponseVariant1RollingReleaseAdvancementType.Automatic,
                "manual-approval" => GetRollingReleaseV2ResponseVariant1RollingReleaseAdvancementType.ManualApproval,
                _ => null,
            };
        }
    }
}