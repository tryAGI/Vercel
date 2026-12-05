
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKSharedf1ca910b1cbfa70dDismissedToastAction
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
    public static class AutoSDKSharedf1ca910b1cbfa70dDismissedToastActionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedf1ca910b1cbfa70dDismissedToastAction value)
        {
            return value switch
            {
                AutoSDKSharedf1ca910b1cbfa70dDismissedToastAction.Accept => "accept",
                AutoSDKSharedf1ca910b1cbfa70dDismissedToastAction.Cancel => "cancel",
                AutoSDKSharedf1ca910b1cbfa70dDismissedToastAction.Delete => "delete",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedf1ca910b1cbfa70dDismissedToastAction? ToEnum(string value)
        {
            return value switch
            {
                "accept" => AutoSDKSharedf1ca910b1cbfa70dDismissedToastAction.Accept,
                "cancel" => AutoSDKSharedf1ca910b1cbfa70dDismissedToastAction.Cancel,
                "delete" => AutoSDKSharedf1ca910b1cbfa70dDismissedToastAction.Delete,
                _ => null,
            };
        }
    }
}