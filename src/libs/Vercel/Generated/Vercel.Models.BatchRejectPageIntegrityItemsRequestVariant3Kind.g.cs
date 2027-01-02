
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum BatchRejectPageIntegrityItemsRequestVariant3Kind
    {
        /// <summary>
        ///
        /// </summary>
        ConnectSrc,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class BatchRejectPageIntegrityItemsRequestVariant3KindExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BatchRejectPageIntegrityItemsRequestVariant3Kind value)
        {
            return value switch
            {
                BatchRejectPageIntegrityItemsRequestVariant3Kind.ConnectSrc => "connectSrc",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BatchRejectPageIntegrityItemsRequestVariant3Kind? ToEnum(string value)
        {
            return value switch
            {
                "connectSrc" => BatchRejectPageIntegrityItemsRequestVariant3Kind.ConnectSrc,
                _ => null,
            };
        }
    }
}