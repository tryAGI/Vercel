
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum DeletePageIntegrityResourceRequestEnumType
    {
        /// <summary>
        ///
        /// </summary>
        Script,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class DeletePageIntegrityResourceRequestEnumTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this DeletePageIntegrityResourceRequestEnumType value)
        {
            return value switch
            {
                DeletePageIntegrityResourceRequestEnumType.Script => "script",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static DeletePageIntegrityResourceRequestEnumType? ToEnum(string value)
        {
            return value switch
            {
                "script" => DeletePageIntegrityResourceRequestEnumType.Script,
                _ => null,
            };
        }
    }
}