
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKSharedc096c4bc447c535aIpAction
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
    public static class AutoSDKSharedc096c4bc447c535aIpActionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedc096c4bc447c535aIpAction value)
        {
            return value switch
            {
                AutoSDKSharedc096c4bc447c535aIpAction.Bypass => "bypass",
                AutoSDKSharedc096c4bc447c535aIpAction.Challenge => "challenge",
                AutoSDKSharedc096c4bc447c535aIpAction.Deny => "deny",
                AutoSDKSharedc096c4bc447c535aIpAction.Log => "log",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedc096c4bc447c535aIpAction? ToEnum(string value)
        {
            return value switch
            {
                "bypass" => AutoSDKSharedc096c4bc447c535aIpAction.Bypass,
                "challenge" => AutoSDKSharedc096c4bc447c535aIpAction.Challenge,
                "deny" => AutoSDKSharedc096c4bc447c535aIpAction.Deny,
                "log" => AutoSDKSharedc096c4bc447c535aIpAction.Log,
                _ => null,
            };
        }
    }
}