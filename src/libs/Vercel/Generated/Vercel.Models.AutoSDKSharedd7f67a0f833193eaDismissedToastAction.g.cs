
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKSharedd7f67a0f833193eaDismissedToastAction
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
    public static class AutoSDKSharedd7f67a0f833193eaDismissedToastActionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedd7f67a0f833193eaDismissedToastAction value)
        {
            return value switch
            {
                AutoSDKSharedd7f67a0f833193eaDismissedToastAction.Accept => "accept",
                AutoSDKSharedd7f67a0f833193eaDismissedToastAction.Cancel => "cancel",
                AutoSDKSharedd7f67a0f833193eaDismissedToastAction.Delete => "delete",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedd7f67a0f833193eaDismissedToastAction? ToEnum(string value)
        {
            return value switch
            {
                "accept" => AutoSDKSharedd7f67a0f833193eaDismissedToastAction.Accept,
                "cancel" => AutoSDKSharedd7f67a0f833193eaDismissedToastAction.Cancel,
                "delete" => AutoSDKSharedd7f67a0f833193eaDismissedToastAction.Delete,
                _ => null,
            };
        }
    }
}