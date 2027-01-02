
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum BatchApprovePageIntegrityItemsRequestVariant1Scope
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
    public static class BatchApprovePageIntegrityItemsRequestVariant1ScopeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BatchApprovePageIntegrityItemsRequestVariant1Scope value)
        {
            return value switch
            {
                BatchApprovePageIntegrityItemsRequestVariant1Scope.All => "all",
                BatchApprovePageIntegrityItemsRequestVariant1Scope.Preview => "preview",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BatchApprovePageIntegrityItemsRequestVariant1Scope? ToEnum(string value)
        {
            return value switch
            {
                "all" => BatchApprovePageIntegrityItemsRequestVariant1Scope.All,
                "preview" => BatchApprovePageIntegrityItemsRequestVariant1Scope.Preview,
                _ => null,
            };
        }
    }
}