
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum ApprovePageIntegrityItemRequestVariant3Scope
    {
        /// <summary>
        ///
        /// </summary>
        All,
        /// <summary>
        ///
        /// </summary>
        Preview,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ApprovePageIntegrityItemRequestVariant3ScopeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ApprovePageIntegrityItemRequestVariant3Scope value)
        {
            return value switch
            {
                ApprovePageIntegrityItemRequestVariant3Scope.All => "all",
                ApprovePageIntegrityItemRequestVariant3Scope.Preview => "preview",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ApprovePageIntegrityItemRequestVariant3Scope? ToEnum(string value)
        {
            return value switch
            {
                "all" => ApprovePageIntegrityItemRequestVariant3Scope.All,
                "preview" => ApprovePageIntegrityItemRequestVariant3Scope.Preview,
                _ => null,
            };
        }
    }
}