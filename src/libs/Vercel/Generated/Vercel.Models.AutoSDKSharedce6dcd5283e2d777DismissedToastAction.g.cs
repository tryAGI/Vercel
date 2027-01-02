
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKSharedce6dcd5283e2d777DismissedToastAction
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
    public static class AutoSDKSharedce6dcd5283e2d777DismissedToastActionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedce6dcd5283e2d777DismissedToastAction value)
        {
            return value switch
            {
                AutoSDKSharedce6dcd5283e2d777DismissedToastAction.Accept => "accept",
                AutoSDKSharedce6dcd5283e2d777DismissedToastAction.Cancel => "cancel",
                AutoSDKSharedce6dcd5283e2d777DismissedToastAction.Delete => "delete",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedce6dcd5283e2d777DismissedToastAction? ToEnum(string value)
        {
            return value switch
            {
                "accept" => AutoSDKSharedce6dcd5283e2d777DismissedToastAction.Accept,
                "cancel" => AutoSDKSharedce6dcd5283e2d777DismissedToastAction.Cancel,
                "delete" => AutoSDKSharedce6dcd5283e2d777DismissedToastAction.Delete,
                _ => null,
            };
        }
    }
}