
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum ApprovePageIntegrityItemRequestVariant2Kind
    {
        /// <summary>
        ///
        /// </summary>
        Header,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ApprovePageIntegrityItemRequestVariant2KindExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ApprovePageIntegrityItemRequestVariant2Kind value)
        {
            return value switch
            {
                ApprovePageIntegrityItemRequestVariant2Kind.Header => "header",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ApprovePageIntegrityItemRequestVariant2Kind? ToEnum(string value)
        {
            return value switch
            {
                "header" => ApprovePageIntegrityItemRequestVariant2Kind.Header,
                _ => null,
            };
        }
    }
}