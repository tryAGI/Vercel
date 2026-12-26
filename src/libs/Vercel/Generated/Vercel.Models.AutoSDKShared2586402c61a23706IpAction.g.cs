
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared2586402c61a23706IpAction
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
    public static class AutoSDKShared2586402c61a23706IpActionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared2586402c61a23706IpAction value)
        {
            return value switch
            {
                AutoSDKShared2586402c61a23706IpAction.Bypass => "bypass",
                AutoSDKShared2586402c61a23706IpAction.Challenge => "challenge",
                AutoSDKShared2586402c61a23706IpAction.Deny => "deny",
                AutoSDKShared2586402c61a23706IpAction.Log => "log",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared2586402c61a23706IpAction? ToEnum(string value)
        {
            return value switch
            {
                "bypass" => AutoSDKShared2586402c61a23706IpAction.Bypass,
                "challenge" => AutoSDKShared2586402c61a23706IpAction.Challenge,
                "deny" => AutoSDKShared2586402c61a23706IpAction.Deny,
                "log" => AutoSDKShared2586402c61a23706IpAction.Log,
                _ => null,
            };
        }
    }
}