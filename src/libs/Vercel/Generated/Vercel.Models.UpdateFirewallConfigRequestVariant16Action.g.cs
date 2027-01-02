
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum UpdateFirewallConfigRequestVariant16Action
    {
        /// <summary>
        ///
        /// </summary>
        LogHeadersUpdate,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class UpdateFirewallConfigRequestVariant16ActionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this UpdateFirewallConfigRequestVariant16Action value)
        {
            return value switch
            {
                UpdateFirewallConfigRequestVariant16Action.LogHeadersUpdate => "logHeaders.update",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static UpdateFirewallConfigRequestVariant16Action? ToEnum(string value)
        {
            return value switch
            {
                "logHeaders.update" => UpdateFirewallConfigRequestVariant16Action.LogHeadersUpdate,
                _ => null,
            };
        }
    }
}