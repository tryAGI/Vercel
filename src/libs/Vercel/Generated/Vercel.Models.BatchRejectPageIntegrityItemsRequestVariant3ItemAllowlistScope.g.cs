
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum BatchRejectPageIntegrityItemsRequestVariant3ItemAllowlistScope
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
    public static class BatchRejectPageIntegrityItemsRequestVariant3ItemAllowlistScopeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BatchRejectPageIntegrityItemsRequestVariant3ItemAllowlistScope value)
        {
            return value switch
            {
                BatchRejectPageIntegrityItemsRequestVariant3ItemAllowlistScope.Origin => "origin",
                BatchRejectPageIntegrityItemsRequestVariant3ItemAllowlistScope.Url => "url",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BatchRejectPageIntegrityItemsRequestVariant3ItemAllowlistScope? ToEnum(string value)
        {
            return value switch
            {
                "origin" => BatchRejectPageIntegrityItemsRequestVariant3ItemAllowlistScope.Origin,
                "url" => BatchRejectPageIntegrityItemsRequestVariant3ItemAllowlistScope.Url,
                _ => null,
            };
        }
    }
}