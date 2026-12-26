
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared28527e5724c9dbe4Variant1ValueActionMitigateAction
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
    public static class AutoSDKShared28527e5724c9dbe4Variant1ValueActionMitigateActionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared28527e5724c9dbe4Variant1ValueActionMitigateAction value)
        {
            return value switch
            {
                AutoSDKShared28527e5724c9dbe4Variant1ValueActionMitigateAction.Challenge => "challenge",
                AutoSDKShared28527e5724c9dbe4Variant1ValueActionMitigateAction.Deny => "deny",
                AutoSDKShared28527e5724c9dbe4Variant1ValueActionMitigateAction.Log => "log",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared28527e5724c9dbe4Variant1ValueActionMitigateAction? ToEnum(string value)
        {
            return value switch
            {
                "challenge" => AutoSDKShared28527e5724c9dbe4Variant1ValueActionMitigateAction.Challenge,
                "deny" => AutoSDKShared28527e5724c9dbe4Variant1ValueActionMitigateAction.Deny,
                "log" => AutoSDKShared28527e5724c9dbe4Variant1ValueActionMitigateAction.Log,
                _ => null,
            };
        }
    }
}