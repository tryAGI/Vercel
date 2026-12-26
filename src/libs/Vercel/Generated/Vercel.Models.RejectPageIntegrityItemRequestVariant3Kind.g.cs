
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum RejectPageIntegrityItemRequestVariant3Kind
    {
        /// <summary>
        ///
        /// </summary>
        ConnectSrc,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class RejectPageIntegrityItemRequestVariant3KindExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this RejectPageIntegrityItemRequestVariant3Kind value)
        {
            return value switch
            {
                RejectPageIntegrityItemRequestVariant3Kind.ConnectSrc => "connectSrc",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static RejectPageIntegrityItemRequestVariant3Kind? ToEnum(string value)
        {
            return value switch
            {
                "connectSrc" => RejectPageIntegrityItemRequestVariant3Kind.ConnectSrc,
                _ => null,
            };
        }
    }
}