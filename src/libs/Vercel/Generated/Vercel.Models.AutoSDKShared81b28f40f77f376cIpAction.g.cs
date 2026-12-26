
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared81b28f40f77f376cIpAction
    {
        /// <summary>
        ///
        /// </summary>
        Bypass,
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
    public static class AutoSDKShared81b28f40f77f376cIpActionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared81b28f40f77f376cIpAction value)
        {
            return value switch
            {
                AutoSDKShared81b28f40f77f376cIpAction.Bypass => "bypass",
                AutoSDKShared81b28f40f77f376cIpAction.Challenge => "challenge",
                AutoSDKShared81b28f40f77f376cIpAction.Deny => "deny",
                AutoSDKShared81b28f40f77f376cIpAction.Log => "log",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared81b28f40f77f376cIpAction? ToEnum(string value)
        {
            return value switch
            {
                "bypass" => AutoSDKShared81b28f40f77f376cIpAction.Bypass,
                "challenge" => AutoSDKShared81b28f40f77f376cIpAction.Challenge,
                "deny" => AutoSDKShared81b28f40f77f376cIpAction.Deny,
                "log" => AutoSDKShared81b28f40f77f376cIpAction.Log,
                _ => null,
            };
        }
    }
}