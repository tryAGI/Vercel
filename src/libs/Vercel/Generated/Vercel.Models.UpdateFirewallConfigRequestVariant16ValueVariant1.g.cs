
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum UpdateFirewallConfigRequestVariant16ValueVariant1
    {
        /// <summary>
        ///
        /// </summary>
        Multiply,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class UpdateFirewallConfigRequestVariant16ValueVariant1Extensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this UpdateFirewallConfigRequestVariant16ValueVariant1 value)
        {
            return value switch
            {
                UpdateFirewallConfigRequestVariant16ValueVariant1.Multiply => "*",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static UpdateFirewallConfigRequestVariant16ValueVariant1? ToEnum(string value)
        {
            return value switch
            {
                "*" => UpdateFirewallConfigRequestVariant16ValueVariant1.Multiply,
                _ => null,
            };
        }
    }
}