
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum BatchApprovePageIntegrityItemsRequestVariant3ItemAllowlistScope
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
    public static class BatchApprovePageIntegrityItemsRequestVariant3ItemAllowlistScopeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BatchApprovePageIntegrityItemsRequestVariant3ItemAllowlistScope value)
        {
            return value switch
            {
                BatchApprovePageIntegrityItemsRequestVariant3ItemAllowlistScope.Origin => "origin",
                BatchApprovePageIntegrityItemsRequestVariant3ItemAllowlistScope.Url => "url",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BatchApprovePageIntegrityItemsRequestVariant3ItemAllowlistScope? ToEnum(string value)
        {
            return value switch
            {
                "origin" => BatchApprovePageIntegrityItemsRequestVariant3ItemAllowlistScope.Origin,
                "url" => BatchApprovePageIntegrityItemsRequestVariant3ItemAllowlistScope.Url,
                _ => null,
            };
        }
    }
}