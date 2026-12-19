
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum RejectPageIntegrityItemRequestVariant3AllowlistScope
    {
        /// <summary>
        ///
        /// </summary>
        Origin,
        /// <summary>
        ///
        /// </summary>
        Url,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class RejectPageIntegrityItemRequestVariant3AllowlistScopeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this RejectPageIntegrityItemRequestVariant3AllowlistScope value)
        {
            return value switch
            {
                RejectPageIntegrityItemRequestVariant3AllowlistScope.Origin => "origin",
                RejectPageIntegrityItemRequestVariant3AllowlistScope.Url => "url",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static RejectPageIntegrityItemRequestVariant3AllowlistScope? ToEnum(string value)
        {
            return value switch
            {
                "origin" => RejectPageIntegrityItemRequestVariant3AllowlistScope.Origin,
                "url" => RejectPageIntegrityItemRequestVariant3AllowlistScope.Url,
                _ => null,
            };
        }
    }
}