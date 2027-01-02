
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum UpdateFirewallConfigRequestVariant13Action
    {
        /// <summary>
        ///
        /// </summary>
        ManagedRulesUpdate,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class UpdateFirewallConfigRequestVariant13ActionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this UpdateFirewallConfigRequestVariant13Action value)
        {
            return value switch
            {
                UpdateFirewallConfigRequestVariant13Action.ManagedRulesUpdate => "managedRules.update",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static UpdateFirewallConfigRequestVariant13Action? ToEnum(string value)
        {
            return value switch
            {
                "managedRules.update" => UpdateFirewallConfigRequestVariant13Action.ManagedRulesUpdate,
                _ => null,
            };
        }
    }
}