
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum RejectPageIntegrityItemRequestVariant2Kind
    {
        /// <summary>
        ///
        /// </summary>
        Header,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class RejectPageIntegrityItemRequestVariant2KindExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this RejectPageIntegrityItemRequestVariant2Kind value)
        {
            return value switch
            {
                RejectPageIntegrityItemRequestVariant2Kind.Header => "header",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static RejectPageIntegrityItemRequestVariant2Kind? ToEnum(string value)
        {
            return value switch
            {
                "header" => RejectPageIntegrityItemRequestVariant2Kind.Header,
                _ => null,
            };
        }
    }
}