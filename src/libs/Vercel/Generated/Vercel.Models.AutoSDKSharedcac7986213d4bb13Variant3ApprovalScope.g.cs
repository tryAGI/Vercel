
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKSharedcac7986213d4bb13Variant3ApprovalScope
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
    public static class AutoSDKSharedcac7986213d4bb13Variant3ApprovalScopeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedcac7986213d4bb13Variant3ApprovalScope value)
        {
            return value switch
            {
                AutoSDKSharedcac7986213d4bb13Variant3ApprovalScope.All => "all",
                AutoSDKSharedcac7986213d4bb13Variant3ApprovalScope.Preview => "preview",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedcac7986213d4bb13Variant3ApprovalScope? ToEnum(string value)
        {
            return value switch
            {
                "all" => AutoSDKSharedcac7986213d4bb13Variant3ApprovalScope.All,
                "preview" => AutoSDKSharedcac7986213d4bb13Variant3ApprovalScope.Preview,
                _ => null,
            };
        }
    }
}