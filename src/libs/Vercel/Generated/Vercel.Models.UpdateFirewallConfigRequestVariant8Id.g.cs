
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum UpdateFirewallConfigRequestVariant8Id
    {
        /// <summary>
        ///
        /// </summary>
        Gen,
        /// <summary>
        ///
        /// </summary>
        Java,
        /// <summary>
        ///
        /// </summary>
        Lfi,
        /// <summary>
        ///
        /// </summary>
        Ma,
        /// <summary>
        ///
        /// </summary>
        Php,
        /// <summary>
        ///
        /// </summary>
        Rce,
        /// <summary>
        ///
        /// </summary>
        Rfi,
        /// <summary>
        ///
        /// </summary>
        Sd,
        /// <summary>
        ///
        /// </summary>
        Sf,
        /// <summary>
        ///
        /// </summary>
        Sqli,
        /// <summary>
        ///
        /// </summary>
        Xss,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class UpdateFirewallConfigRequestVariant8IdExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this UpdateFirewallConfigRequestVariant8Id value)
        {
            return value switch
            {
                UpdateFirewallConfigRequestVariant8Id.Gen => "gen",
                UpdateFirewallConfigRequestVariant8Id.Java => "java",
                UpdateFirewallConfigRequestVariant8Id.Lfi => "lfi",
                UpdateFirewallConfigRequestVariant8Id.Ma => "ma",
                UpdateFirewallConfigRequestVariant8Id.Php => "php",
                UpdateFirewallConfigRequestVariant8Id.Rce => "rce",
                UpdateFirewallConfigRequestVariant8Id.Rfi => "rfi",
                UpdateFirewallConfigRequestVariant8Id.Sd => "sd",
                UpdateFirewallConfigRequestVariant8Id.Sf => "sf",
                UpdateFirewallConfigRequestVariant8Id.Sqli => "sqli",
                UpdateFirewallConfigRequestVariant8Id.Xss => "xss",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static UpdateFirewallConfigRequestVariant8Id? ToEnum(string value)
        {
            return value switch
            {
                "gen" => UpdateFirewallConfigRequestVariant8Id.Gen,
                "java" => UpdateFirewallConfigRequestVariant8Id.Java,
                "lfi" => UpdateFirewallConfigRequestVariant8Id.Lfi,
                "ma" => UpdateFirewallConfigRequestVariant8Id.Ma,
                "php" => UpdateFirewallConfigRequestVariant8Id.Php,
                "rce" => UpdateFirewallConfigRequestVariant8Id.Rce,
                "rfi" => UpdateFirewallConfigRequestVariant8Id.Rfi,
                "sd" => UpdateFirewallConfigRequestVariant8Id.Sd,
                "sf" => UpdateFirewallConfigRequestVariant8Id.Sf,
                "sqli" => UpdateFirewallConfigRequestVariant8Id.Sqli,
                "xss" => UpdateFirewallConfigRequestVariant8Id.Xss,
                _ => null,
            };
        }
    }
}