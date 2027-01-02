
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum UpdateFirewallConfigRequestVariant1Action
    {
        /// <summary>
        ///
        /// </summary>
        RulesetActionUpdate,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class UpdateFirewallConfigRequestVariant1ActionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this UpdateFirewallConfigRequestVariant1Action value)
        {
            return value switch
            {
                UpdateFirewallConfigRequestVariant1Action.RulesetActionUpdate => "rulesetAction.update",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static UpdateFirewallConfigRequestVariant1Action? ToEnum(string value)
        {
            return value switch
            {
                "rulesetAction.update" => UpdateFirewallConfigRequestVariant1Action.RulesetActionUpdate,
                _ => null,
            };
        }
    }
}