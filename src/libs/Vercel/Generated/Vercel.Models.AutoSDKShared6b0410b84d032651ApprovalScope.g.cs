
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared6b0410b84d032651ApprovalScope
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
    public static class AutoSDKShared6b0410b84d032651ApprovalScopeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared6b0410b84d032651ApprovalScope value)
        {
            return value switch
            {
                AutoSDKShared6b0410b84d032651ApprovalScope.All => "all",
                AutoSDKShared6b0410b84d032651ApprovalScope.Preview => "preview",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared6b0410b84d032651ApprovalScope? ToEnum(string value)
        {
            return value switch
            {
                "all" => AutoSDKShared6b0410b84d032651ApprovalScope.All,
                "preview" => AutoSDKShared6b0410b84d032651ApprovalScope.Preview,
                _ => null,
            };
        }
    }
}