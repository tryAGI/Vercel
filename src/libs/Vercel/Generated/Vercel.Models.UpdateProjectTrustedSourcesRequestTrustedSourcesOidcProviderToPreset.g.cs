
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum UpdateProjectTrustedSourcesRequestTrustedSourcesOidcProviderToPreset
    {
        /// <summary>
        ///
        /// </summary>
        AllCustom,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class UpdateProjectTrustedSourcesRequestTrustedSourcesOidcProviderToPresetExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this UpdateProjectTrustedSourcesRequestTrustedSourcesOidcProviderToPreset value)
        {
            return value switch
            {
                UpdateProjectTrustedSourcesRequestTrustedSourcesOidcProviderToPreset.AllCustom => "all-custom",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static UpdateProjectTrustedSourcesRequestTrustedSourcesOidcProviderToPreset? ToEnum(string value)
        {
            return value switch
            {
                "all-custom" => UpdateProjectTrustedSourcesRequestTrustedSourcesOidcProviderToPreset.AllCustom,
                _ => null,
            };
        }
    }
}