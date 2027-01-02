
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum BatchApprovePageIntegrityItemsRequestVariant3Scope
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
    public static class BatchApprovePageIntegrityItemsRequestVariant3ScopeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BatchApprovePageIntegrityItemsRequestVariant3Scope value)
        {
            return value switch
            {
                BatchApprovePageIntegrityItemsRequestVariant3Scope.All => "all",
                BatchApprovePageIntegrityItemsRequestVariant3Scope.Preview => "preview",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BatchApprovePageIntegrityItemsRequestVariant3Scope? ToEnum(string value)
        {
            return value switch
            {
                "all" => BatchApprovePageIntegrityItemsRequestVariant3Scope.All,
                "preview" => BatchApprovePageIntegrityItemsRequestVariant3Scope.Preview,
                _ => null,
            };
        }
    }
}