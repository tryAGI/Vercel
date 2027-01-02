
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum BatchDeletePageIntegrityItemsRequestVariant3Kind
    {
        /// <summary>
        ///
        /// </summary>
        ConnectSrc,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class BatchDeletePageIntegrityItemsRequestVariant3KindExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BatchDeletePageIntegrityItemsRequestVariant3Kind value)
        {
            return value switch
            {
                BatchDeletePageIntegrityItemsRequestVariant3Kind.ConnectSrc => "connectSrc",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BatchDeletePageIntegrityItemsRequestVariant3Kind? ToEnum(string value)
        {
            return value switch
            {
                "connectSrc" => BatchDeletePageIntegrityItemsRequestVariant3Kind.ConnectSrc,
                _ => null,
            };
        }
    }
}