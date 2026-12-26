
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum UpdateFirewallConfigRequestVariant15Action
    {
        /// <summary>
        ///
        /// </summary>
        BotIdToggle,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class UpdateFirewallConfigRequestVariant15ActionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this UpdateFirewallConfigRequestVariant15Action value)
        {
            return value switch
            {
                UpdateFirewallConfigRequestVariant15Action.BotIdToggle => "botId.toggle",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static UpdateFirewallConfigRequestVariant15Action? ToEnum(string value)
        {
            return value switch
            {
                "botId.toggle" => UpdateFirewallConfigRequestVariant15Action.BotIdToggle,
                _ => null,
            };
        }
    }
}