
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum UpdateProjectTrustedSourcesRequestTrustedSourcesProjectsCustomAllowItemFromPreset
    {
        /// <summary>
        ///
        /// </summary>
        AllCustom,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class UpdateProjectTrustedSourcesRequestTrustedSourcesProjectsCustomAllowItemFromPresetExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this UpdateProjectTrustedSourcesRequestTrustedSourcesProjectsCustomAllowItemFromPreset value)
        {
            return value switch
            {
                UpdateProjectTrustedSourcesRequestTrustedSourcesProjectsCustomAllowItemFromPreset.AllCustom => "all-custom",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static UpdateProjectTrustedSourcesRequestTrustedSourcesProjectsCustomAllowItemFromPreset? ToEnum(string value)
        {
            return value switch
            {
                "all-custom" => UpdateProjectTrustedSourcesRequestTrustedSourcesProjectsCustomAllowItemFromPreset.AllCustom,
                _ => null,
            };
        }
    }
}