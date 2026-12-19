
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum ApprovePageIntegrityItemRequestVariant3AllowlistScope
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
    public static class ApprovePageIntegrityItemRequestVariant3AllowlistScopeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ApprovePageIntegrityItemRequestVariant3AllowlistScope value)
        {
            return value switch
            {
                ApprovePageIntegrityItemRequestVariant3AllowlistScope.Origin => "origin",
                ApprovePageIntegrityItemRequestVariant3AllowlistScope.Url => "url",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ApprovePageIntegrityItemRequestVariant3AllowlistScope? ToEnum(string value)
        {
            return value switch
            {
                "origin" => ApprovePageIntegrityItemRequestVariant3AllowlistScope.Origin,
                "url" => ApprovePageIntegrityItemRequestVariant3AllowlistScope.Url,
                _ => null,
            };
        }
    }
}