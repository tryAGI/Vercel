
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKSharedb0c8db29026070a2Variant3ApprovalScope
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
    public static class AutoSDKSharedb0c8db29026070a2Variant3ApprovalScopeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedb0c8db29026070a2Variant3ApprovalScope value)
        {
            return value switch
            {
                AutoSDKSharedb0c8db29026070a2Variant3ApprovalScope.All => "all",
                AutoSDKSharedb0c8db29026070a2Variant3ApprovalScope.Preview => "preview",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedb0c8db29026070a2Variant3ApprovalScope? ToEnum(string value)
        {
            return value switch
            {
                "all" => AutoSDKSharedb0c8db29026070a2Variant3ApprovalScope.All,
                "preview" => AutoSDKSharedb0c8db29026070a2Variant3ApprovalScope.Preview,
                _ => null,
            };
        }
    }
}