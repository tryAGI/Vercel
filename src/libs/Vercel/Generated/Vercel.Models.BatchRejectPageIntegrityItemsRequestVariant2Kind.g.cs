
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum BatchRejectPageIntegrityItemsRequestVariant2Kind
    {
        /// <summary>
        ///
        /// </summary>
        Header,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class BatchRejectPageIntegrityItemsRequestVariant2KindExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BatchRejectPageIntegrityItemsRequestVariant2Kind value)
        {
            return value switch
            {
                BatchRejectPageIntegrityItemsRequestVariant2Kind.Header => "header",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BatchRejectPageIntegrityItemsRequestVariant2Kind? ToEnum(string value)
        {
            return value switch
            {
                "header" => BatchRejectPageIntegrityItemsRequestVariant2Kind.Header,
                _ => null,
            };
        }
    }
}