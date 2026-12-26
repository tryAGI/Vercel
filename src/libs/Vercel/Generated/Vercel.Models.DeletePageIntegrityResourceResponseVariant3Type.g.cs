
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum DeletePageIntegrityResourceResponseVariant3Type
    {
        /// <summary>
        ///
        /// </summary>
        ConnectSrc,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class DeletePageIntegrityResourceResponseVariant3TypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this DeletePageIntegrityResourceResponseVariant3Type value)
        {
            return value switch
            {
                DeletePageIntegrityResourceResponseVariant3Type.ConnectSrc => "connectSrc",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static DeletePageIntegrityResourceResponseVariant3Type? ToEnum(string value)
        {
            return value switch
            {
                "connectSrc" => DeletePageIntegrityResourceResponseVariant3Type.ConnectSrc,
                _ => null,
            };
        }
    }
}