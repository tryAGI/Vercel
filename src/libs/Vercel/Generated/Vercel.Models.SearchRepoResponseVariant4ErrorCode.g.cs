
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum SearchRepoResponseVariant4ErrorCode
    {
        /// <summary>
        ///
        /// </summary>
        InstallationNotFound,
        /// <summary>
        ///
        /// </summary>
        InstallationSelectionRequired,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class SearchRepoResponseVariant4ErrorCodeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this SearchRepoResponseVariant4ErrorCode value)
        {
            return value switch
            {
                SearchRepoResponseVariant4ErrorCode.InstallationNotFound => "installation_not_found",
                SearchRepoResponseVariant4ErrorCode.InstallationSelectionRequired => "installation_selection_required",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static SearchRepoResponseVariant4ErrorCode? ToEnum(string value)
        {
            return value switch
            {
                "installation_not_found" => SearchRepoResponseVariant4ErrorCode.InstallationNotFound,
                "installation_selection_required" => SearchRepoResponseVariant4ErrorCode.InstallationSelectionRequired,
                _ => null,
            };
        }
    }
}