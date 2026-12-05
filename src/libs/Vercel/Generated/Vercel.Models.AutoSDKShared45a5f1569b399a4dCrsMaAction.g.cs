
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared45a5f1569b399a4dCrsMaAction
    {
        /// <summary>
        ///
        /// </summary>
        Deny,
        /// <summary>
        ///
        /// </summary>
        Log,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKShared45a5f1569b399a4dCrsMaActionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared45a5f1569b399a4dCrsMaAction value)
        {
            return value switch
            {
                AutoSDKShared45a5f1569b399a4dCrsMaAction.Deny => "deny",
                AutoSDKShared45a5f1569b399a4dCrsMaAction.Log => "log",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared45a5f1569b399a4dCrsMaAction? ToEnum(string value)
        {
            return value switch
            {
                "deny" => AutoSDKShared45a5f1569b399a4dCrsMaAction.Deny,
                "log" => AutoSDKShared45a5f1569b399a4dCrsMaAction.Log,
                _ => null,
            };
        }
    }
}