
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum UpdateFirewallConfigRequestVariant14Action
    {
        /// <summary>
        ///
        /// </summary>
        ManagedRuleGroupUpdate,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class UpdateFirewallConfigRequestVariant14ActionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this UpdateFirewallConfigRequestVariant14Action value)
        {
            return value switch
            {
                UpdateFirewallConfigRequestVariant14Action.ManagedRuleGroupUpdate => "managedRuleGroup.update",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static UpdateFirewallConfigRequestVariant14Action? ToEnum(string value)
        {
            return value switch
            {
                "managedRuleGroup.update" => UpdateFirewallConfigRequestVariant14Action.ManagedRuleGroupUpdate,
                _ => null,
            };
        }
    }
}