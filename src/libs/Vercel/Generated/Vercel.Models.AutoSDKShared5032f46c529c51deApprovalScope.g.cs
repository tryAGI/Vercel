
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared5032f46c529c51deApprovalScope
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
    public static class AutoSDKShared5032f46c529c51deApprovalScopeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared5032f46c529c51deApprovalScope value)
        {
            return value switch
            {
                AutoSDKShared5032f46c529c51deApprovalScope.All => "all",
                AutoSDKShared5032f46c529c51deApprovalScope.Preview => "preview",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared5032f46c529c51deApprovalScope? ToEnum(string value)
        {
            return value switch
            {
                "all" => AutoSDKShared5032f46c529c51deApprovalScope.All,
                "preview" => AutoSDKShared5032f46c529c51deApprovalScope.Preview,
                _ => null,
            };
        }
    }
}