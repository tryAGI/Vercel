
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum ApprovePageIntegrityItemRequestVariant1Kind
    {
        /// <summary>
        ///
        /// </summary>
        Script,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ApprovePageIntegrityItemRequestVariant1KindExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ApprovePageIntegrityItemRequestVariant1Kind value)
        {
            return value switch
            {
                ApprovePageIntegrityItemRequestVariant1Kind.Script => "script",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ApprovePageIntegrityItemRequestVariant1Kind? ToEnum(string value)
        {
            return value switch
            {
                "script" => ApprovePageIntegrityItemRequestVariant1Kind.Script,
                _ => null,
            };
        }
    }
}