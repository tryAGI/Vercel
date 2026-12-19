
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum SearchRepoResponseVariant6GitAccountProvider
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
    public static class SearchRepoResponseVariant6GitAccountProviderExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this SearchRepoResponseVariant6GitAccountProvider value)
        {
            return value switch
            {
                SearchRepoResponseVariant6GitAccountProvider.Bitbucket => "bitbucket",
                SearchRepoResponseVariant6GitAccountProvider.CursorOrigin => "cursor-origin",
                SearchRepoResponseVariant6GitAccountProvider.Entire => "entire",
                SearchRepoResponseVariant6GitAccountProvider.Github => "github",
                SearchRepoResponseVariant6GitAccountProvider.GithubCustomHost => "github-custom-host",
                SearchRepoResponseVariant6GitAccountProvider.GithubLimited => "github-limited",
                SearchRepoResponseVariant6GitAccountProvider.Gitlab => "gitlab",
                SearchRepoResponseVariant6GitAccountProvider.Vercel => "vercel",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static SearchRepoResponseVariant6GitAccountProvider? ToEnum(string value)
        {
            return value switch
            {
                "bitbucket" => SearchRepoResponseVariant6GitAccountProvider.Bitbucket,
                "cursor-origin" => SearchRepoResponseVariant6GitAccountProvider.CursorOrigin,
                "entire" => SearchRepoResponseVariant6GitAccountProvider.Entire,
                "github" => SearchRepoResponseVariant6GitAccountProvider.Github,
                "github-custom-host" => SearchRepoResponseVariant6GitAccountProvider.GithubCustomHost,
                "github-limited" => SearchRepoResponseVariant6GitAccountProvider.GithubLimited,
                "gitlab" => SearchRepoResponseVariant6GitAccountProvider.Gitlab,
                "vercel" => SearchRepoResponseVariant6GitAccountProvider.Vercel,
                _ => null,
            };
        }
    }
}