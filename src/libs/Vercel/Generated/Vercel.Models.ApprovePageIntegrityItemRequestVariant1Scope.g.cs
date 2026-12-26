
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum ApprovePageIntegrityItemRequestVariant1Scope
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
    public static class ApprovePageIntegrityItemRequestVariant1ScopeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ApprovePageIntegrityItemRequestVariant1Scope value)
        {
            return value switch
            {
                ApprovePageIntegrityItemRequestVariant1Scope.All => "all",
                ApprovePageIntegrityItemRequestVariant1Scope.Preview => "preview",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ApprovePageIntegrityItemRequestVariant1Scope? ToEnum(string value)
        {
            return value switch
            {
                "all" => ApprovePageIntegrityItemRequestVariant1Scope.All,
                "preview" => ApprovePageIntegrityItemRequestVariant1Scope.Preview,
                _ => null,
            };
        }
    }
}