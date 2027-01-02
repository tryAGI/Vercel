
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum DeletePageIntegrityResourceResponseVariant2Type
    {
        /// <summary>
        ///
        /// </summary>
        Header,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class DeletePageIntegrityResourceResponseVariant2TypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this DeletePageIntegrityResourceResponseVariant2Type value)
        {
            return value switch
            {
                DeletePageIntegrityResourceResponseVariant2Type.Header => "header",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static DeletePageIntegrityResourceResponseVariant2Type? ToEnum(string value)
        {
            return value switch
            {
                "header" => DeletePageIntegrityResourceResponseVariant2Type.Header,
                _ => null,
            };
        }
    }
}