
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum BatchApprovePageIntegrityItemsRequestVariant3Kind
    {
        /// <summary>
        ///
        /// </summary>
        ConnectSrc,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class BatchApprovePageIntegrityItemsRequestVariant3KindExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BatchApprovePageIntegrityItemsRequestVariant3Kind value)
        {
            return value switch
            {
                BatchApprovePageIntegrityItemsRequestVariant3Kind.ConnectSrc => "connectSrc",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BatchApprovePageIntegrityItemsRequestVariant3Kind? ToEnum(string value)
        {
            return value switch
            {
                "connectSrc" => BatchApprovePageIntegrityItemsRequestVariant3Kind.ConnectSrc,
                _ => null,
            };
        }
    }
}