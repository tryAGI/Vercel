
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared28527e5724c9dbe4Variant2ValueActionMitigateAction
    {
        /// <summary>
        ///
        /// </summary>
        Challenge,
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
    public static class AutoSDKShared28527e5724c9dbe4Variant2ValueActionMitigateActionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared28527e5724c9dbe4Variant2ValueActionMitigateAction value)
        {
            return value switch
            {
                AutoSDKShared28527e5724c9dbe4Variant2ValueActionMitigateAction.Challenge => "challenge",
                AutoSDKShared28527e5724c9dbe4Variant2ValueActionMitigateAction.Deny => "deny",
                AutoSDKShared28527e5724c9dbe4Variant2ValueActionMitigateAction.Log => "log",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared28527e5724c9dbe4Variant2ValueActionMitigateAction? ToEnum(string value)
        {
            return value switch
            {
                "challenge" => AutoSDKShared28527e5724c9dbe4Variant2ValueActionMitigateAction.Challenge,
                "deny" => AutoSDKShared28527e5724c9dbe4Variant2ValueActionMitigateAction.Deny,
                "log" => AutoSDKShared28527e5724c9dbe4Variant2ValueActionMitigateAction.Log,
                _ => null,
            };
        }
    }
}