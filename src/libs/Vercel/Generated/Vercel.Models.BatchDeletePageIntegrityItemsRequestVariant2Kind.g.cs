
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum BatchDeletePageIntegrityItemsRequestVariant2Kind
    {
        /// <summary>
        ///
        /// </summary>
        Header,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class BatchDeletePageIntegrityItemsRequestVariant2KindExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BatchDeletePageIntegrityItemsRequestVariant2Kind value)
        {
            return value switch
            {
                BatchDeletePageIntegrityItemsRequestVariant2Kind.Header => "header",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BatchDeletePageIntegrityItemsRequestVariant2Kind? ToEnum(string value)
        {
            return value switch
            {
                "header" => BatchDeletePageIntegrityItemsRequestVariant2Kind.Header,
                _ => null,
            };
        }
    }
}