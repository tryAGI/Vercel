
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum DeletePageIntegrityResourceRequestEnumType2
    {
        /// <summary>
        ///
        /// </summary>
        Header,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class DeletePageIntegrityResourceRequestEnumType2Extensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this DeletePageIntegrityResourceRequestEnumType2 value)
        {
            return value switch
            {
                DeletePageIntegrityResourceRequestEnumType2.Header => "header",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static DeletePageIntegrityResourceRequestEnumType2? ToEnum(string value)
        {
            return value switch
            {
                "header" => DeletePageIntegrityResourceRequestEnumType2.Header,
                _ => null,
            };
        }
    }
}