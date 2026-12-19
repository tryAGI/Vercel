
#nullable enable

namespace Vercel
{
    /// <summary>
    /// The network access policy mode. Use "allow-all" to permit all outbound traffic. Use "deny-all" to block all outbound traffic. Use "custom" to specify explicit allow/deny rules.<br/>
    /// Example: custom
    /// </summary>
    public enum AutoSDKShared6b66ae39fff6a187Mode
    {
        /// <summary>
        ///
        /// </summary>
        AllowAll,
        /// <summary>
        ///
        /// </summary>
        Custom,
        /// <summary>
        ///
        /// </summary>
        DefaultAllow,
        /// <summary>
        ///
        /// </summary>
        DefaultDeny,
        /// <summary>
        ///
        /// </summary>
        DenyAll,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKShared6b66ae39fff6a187ModeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared6b66ae39fff6a187Mode value)
        {
            return value switch
            {
                AutoSDKShared6b66ae39fff6a187Mode.AllowAll => "allow-all",
                AutoSDKShared6b66ae39fff6a187Mode.Custom => "custom",
                AutoSDKShared6b66ae39fff6a187Mode.DefaultAllow => "default-allow",
                AutoSDKShared6b66ae39fff6a187Mode.DefaultDeny => "default-deny",
                AutoSDKShared6b66ae39fff6a187Mode.DenyAll => "deny-all",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared6b66ae39fff6a187Mode? ToEnum(string value)
        {
            return value switch
            {
                "allow-all" => AutoSDKShared6b66ae39fff6a187Mode.AllowAll,
                "custom" => AutoSDKShared6b66ae39fff6a187Mode.Custom,
                "default-allow" => AutoSDKShared6b66ae39fff6a187Mode.DefaultAllow,
                "default-deny" => AutoSDKShared6b66ae39fff6a187Mode.DefaultDeny,
                "deny-all" => AutoSDKShared6b66ae39fff6a187Mode.DenyAll,
                _ => null,
            };
        }
    }
}