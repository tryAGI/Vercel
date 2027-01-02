
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum UpdateFirewallConfigRequestVariant12Action
    {
        /// <summary>
        ///
        /// </summary>
        IpRemove,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class UpdateFirewallConfigRequestVariant12ActionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this UpdateFirewallConfigRequestVariant12Action value)
        {
            return value switch
            {
                UpdateFirewallConfigRequestVariant12Action.IpRemove => "ip.remove",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static UpdateFirewallConfigRequestVariant12Action? ToEnum(string value)
        {
            return value switch
            {
                "ip.remove" => UpdateFirewallConfigRequestVariant12Action.IpRemove,
                _ => null,
            };
        }
    }
}