
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum DeletePageIntegrityResourceRequestEnumType3
    {
        /// <summary>
        ///
        /// </summary>
        ConnectSrc,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class DeletePageIntegrityResourceRequestEnumType3Extensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this DeletePageIntegrityResourceRequestEnumType3 value)
        {
            return value switch
            {
                DeletePageIntegrityResourceRequestEnumType3.ConnectSrc => "connectSrc",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static DeletePageIntegrityResourceRequestEnumType3? ToEnum(string value)
        {
            return value switch
            {
                "connectSrc" => DeletePageIntegrityResourceRequestEnumType3.ConnectSrc,
                _ => null,
            };
        }
    }
}