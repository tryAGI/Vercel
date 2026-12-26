
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum ListPageIntegrityItemsEnvironment
    {
        /// <summary>
        ///
        /// </summary>
        Preview,
        /// <summary>
        ///
        /// </summary>
        Production,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ListPageIntegrityItemsEnvironmentExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ListPageIntegrityItemsEnvironment value)
        {
            return value switch
            {
                ListPageIntegrityItemsEnvironment.Preview => "preview",
                ListPageIntegrityItemsEnvironment.Production => "production",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ListPageIntegrityItemsEnvironment? ToEnum(string value)
        {
            return value switch
            {
                "preview" => ListPageIntegrityItemsEnvironment.Preview,
                "production" => ListPageIntegrityItemsEnvironment.Production,
                _ => null,
            };
        }
    }
}