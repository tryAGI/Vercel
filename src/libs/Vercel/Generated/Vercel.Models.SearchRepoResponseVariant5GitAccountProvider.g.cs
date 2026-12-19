
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum SearchRepoResponseVariant5GitAccountProvider
    {
        /// <summary>
        ///
        /// </summary>
        Entire,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class SearchRepoResponseVariant5GitAccountProviderExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this SearchRepoResponseVariant5GitAccountProvider value)
        {
            return value switch
            {
                SearchRepoResponseVariant5GitAccountProvider.Entire => "entire",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static SearchRepoResponseVariant5GitAccountProvider? ToEnum(string value)
        {
            return value switch
            {
                "entire" => SearchRepoResponseVariant5GitAccountProvider.Entire,
                _ => null,
            };
        }
    }
}