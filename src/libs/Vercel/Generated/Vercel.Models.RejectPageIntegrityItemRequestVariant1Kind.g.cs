
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum RejectPageIntegrityItemRequestVariant1Kind
    {
        /// <summary>
        ///
        /// </summary>
        Script,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class RejectPageIntegrityItemRequestVariant1KindExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this RejectPageIntegrityItemRequestVariant1Kind value)
        {
            return value switch
            {
                RejectPageIntegrityItemRequestVariant1Kind.Script => "script",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static RejectPageIntegrityItemRequestVariant1Kind? ToEnum(string value)
        {
            return value switch
            {
                "script" => RejectPageIntegrityItemRequestVariant1Kind.Script,
                _ => null,
            };
        }
    }
}