
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum UpdateProjectTrustedSourcesRequestTrustedSourcesProjectsCustomAllowItemToPreset
    {
        /// <summary>
        ///
        /// </summary>
        AllCustom,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class UpdateProjectTrustedSourcesRequestTrustedSourcesProjectsCustomAllowItemToPresetExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this UpdateProjectTrustedSourcesRequestTrustedSourcesProjectsCustomAllowItemToPreset value)
        {
            return value switch
            {
                UpdateProjectTrustedSourcesRequestTrustedSourcesProjectsCustomAllowItemToPreset.AllCustom => "all-custom",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static UpdateProjectTrustedSourcesRequestTrustedSourcesProjectsCustomAllowItemToPreset? ToEnum(string value)
        {
            return value switch
            {
                "all-custom" => UpdateProjectTrustedSourcesRequestTrustedSourcesProjectsCustomAllowItemToPreset.AllCustom,
                _ => null,
            };
        }
    }
}