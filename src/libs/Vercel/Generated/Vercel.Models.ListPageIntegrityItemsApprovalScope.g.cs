
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum ListPageIntegrityItemsApprovalScope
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
    public static class ListPageIntegrityItemsApprovalScopeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ListPageIntegrityItemsApprovalScope value)
        {
            return value switch
            {
                ListPageIntegrityItemsApprovalScope.All => "all",
                ListPageIntegrityItemsApprovalScope.Preview => "preview",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ListPageIntegrityItemsApprovalScope? ToEnum(string value)
        {
            return value switch
            {
                "all" => ListPageIntegrityItemsApprovalScope.All,
                "preview" => ListPageIntegrityItemsApprovalScope.Preview,
                _ => null,
            };
        }
    }
}