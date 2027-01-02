
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum BatchApprovePageIntegrityItemsRequestVariant2Kind
    {
        /// <summary>
        ///
        /// </summary>
        Header,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class BatchApprovePageIntegrityItemsRequestVariant2KindExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BatchApprovePageIntegrityItemsRequestVariant2Kind value)
        {
            return value switch
            {
                BatchApprovePageIntegrityItemsRequestVariant2Kind.Header => "header",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BatchApprovePageIntegrityItemsRequestVariant2Kind? ToEnum(string value)
        {
            return value switch
            {
                "header" => BatchApprovePageIntegrityItemsRequestVariant2Kind.Header,
                _ => null,
            };
        }
    }
}