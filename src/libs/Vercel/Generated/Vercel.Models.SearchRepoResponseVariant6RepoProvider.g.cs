
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum SearchRepoResponseVariant6RepoProvider
    {
        /// <summary>
        ///
        /// </summary>
        Bitbucket,
        /// <summary>
        ///
        /// </summary>
        CursorOrigin,
        /// <summary>
        ///
        /// </summary>
        Entire,
        /// <summary>
        ///
        /// </summary>
        Github,
        /// <summary>
        ///
        /// </summary>
        GithubCustomHost,
        /// <summary>
        ///
        /// </summary>
        GithubLimited,
        /// <summary>
        ///
        /// </summary>
        Gitlab,
        /// <summary>
        ///
        /// </summary>
        Vercel,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class SearchRepoResponseVariant6RepoProviderExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this SearchRepoResponseVariant6RepoProvider value)
        {
            return value switch
            {
                SearchRepoResponseVariant6RepoProvider.Bitbucket => "bitbucket",
                SearchRepoResponseVariant6RepoProvider.CursorOrigin => "cursor-origin",
                SearchRepoResponseVariant6RepoProvider.Entire => "entire",
                SearchRepoResponseVariant6RepoProvider.Github => "github",
                SearchRepoResponseVariant6RepoProvider.GithubCustomHost => "github-custom-host",
                SearchRepoResponseVariant6RepoProvider.GithubLimited => "github-limited",
                SearchRepoResponseVariant6RepoProvider.Gitlab => "gitlab",
                SearchRepoResponseVariant6RepoProvider.Vercel => "vercel",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static SearchRepoResponseVariant6RepoProvider? ToEnum(string value)
        {
            return value switch
            {
                "bitbucket" => SearchRepoResponseVariant6RepoProvider.Bitbucket,
                "cursor-origin" => SearchRepoResponseVariant6RepoProvider.CursorOrigin,
                "entire" => SearchRepoResponseVariant6RepoProvider.Entire,
                "github" => SearchRepoResponseVariant6RepoProvider.Github,
                "github-custom-host" => SearchRepoResponseVariant6RepoProvider.GithubCustomHost,
                "github-limited" => SearchRepoResponseVariant6RepoProvider.GithubLimited,
                "gitlab" => SearchRepoResponseVariant6RepoProvider.Gitlab,
                "vercel" => SearchRepoResponseVariant6RepoProvider.Vercel,
                _ => null,
            };
        }
    }
}