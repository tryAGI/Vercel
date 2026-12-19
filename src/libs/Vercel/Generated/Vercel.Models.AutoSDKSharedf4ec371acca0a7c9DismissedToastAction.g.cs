
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKSharedf4ec371acca0a7c9DismissedToastAction
    {
        /// <summary>
        ///
        /// </summary>
        Accept,
        /// <summary>
        ///
        /// </summary>
        Cancel,
        /// <summary>
        ///
        /// </summary>
        Delete,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKSharedf4ec371acca0a7c9DismissedToastActionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedf4ec371acca0a7c9DismissedToastAction value)
        {
            return value switch
            {
                AutoSDKSharedf4ec371acca0a7c9DismissedToastAction.Accept => "accept",
                AutoSDKSharedf4ec371acca0a7c9DismissedToastAction.Cancel => "cancel",
                AutoSDKSharedf4ec371acca0a7c9DismissedToastAction.Delete => "delete",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedf4ec371acca0a7c9DismissedToastAction? ToEnum(string value)
        {
            return value switch
            {
                "accept" => AutoSDKSharedf4ec371acca0a7c9DismissedToastAction.Accept,
                "cancel" => AutoSDKSharedf4ec371acca0a7c9DismissedToastAction.Cancel,
                "delete" => AutoSDKSharedf4ec371acca0a7c9DismissedToastAction.Delete,
                _ => null,
            };
        }
    }
}