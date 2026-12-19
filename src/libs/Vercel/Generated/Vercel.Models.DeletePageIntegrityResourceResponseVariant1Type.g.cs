
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum DeletePageIntegrityResourceResponseVariant1Type
    {
        /// <summary>
        ///
        /// </summary>
        Script,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class DeletePageIntegrityResourceResponseVariant1TypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this DeletePageIntegrityResourceResponseVariant1Type value)
        {
            return value switch
            {
                DeletePageIntegrityResourceResponseVariant1Type.Script => "script",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static DeletePageIntegrityResourceResponseVariant1Type? ToEnum(string value)
        {
            return value switch
            {
                "script" => DeletePageIntegrityResourceResponseVariant1Type.Script,
                _ => null,
            };
        }
    }
}