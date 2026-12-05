
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum SearchRepoResponseVariant6RepoOwnerType
    {
        /// <summary>
        ///
        /// </summary>
        Team,
        /// <summary>
        ///
        /// </summary>
        User,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class SearchRepoResponseVariant6RepoOwnerTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this SearchRepoResponseVariant6RepoOwnerType value)
        {
            return value switch
            {
                SearchRepoResponseVariant6RepoOwnerType.Team => "team",
                SearchRepoResponseVariant6RepoOwnerType.User => "user",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static SearchRepoResponseVariant6RepoOwnerType? ToEnum(string value)
        {
            return value switch
            {
                "team" => SearchRepoResponseVariant6RepoOwnerType.Team,
                "user" => SearchRepoResponseVariant6RepoOwnerType.User,
                _ => null,
            };
        }
    }
}