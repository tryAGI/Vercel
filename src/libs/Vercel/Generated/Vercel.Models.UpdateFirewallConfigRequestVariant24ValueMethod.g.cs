
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum UpdateFirewallConfigRequestVariant24ValueMethod
    {
        /// <summary>
        ///
        /// </summary>
        Multiply,
        /// <summary>
        ///
        /// </summary>
        Delete,
        /// <summary>
        ///
        /// </summary>
        Get,
        /// <summary>
        ///
        /// </summary>
        Head,
        /// <summary>
        ///
        /// </summary>
        Options,
        /// <summary>
        ///
        /// </summary>
        Patch,
        /// <summary>
        ///
        /// </summary>
        Post,
        /// <summary>
        ///
        /// </summary>
        Put,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class UpdateFirewallConfigRequestVariant24ValueMethodExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this UpdateFirewallConfigRequestVariant24ValueMethod value)
        {
            return value switch
            {
                UpdateFirewallConfigRequestVariant24ValueMethod.Multiply => "*",
                UpdateFirewallConfigRequestVariant24ValueMethod.Delete => "DELETE",
                UpdateFirewallConfigRequestVariant24ValueMethod.Get => "GET",
                UpdateFirewallConfigRequestVariant24ValueMethod.Head => "HEAD",
                UpdateFirewallConfigRequestVariant24ValueMethod.Options => "OPTIONS",
                UpdateFirewallConfigRequestVariant24ValueMethod.Patch => "PATCH",
                UpdateFirewallConfigRequestVariant24ValueMethod.Post => "POST",
                UpdateFirewallConfigRequestVariant24ValueMethod.Put => "PUT",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static UpdateFirewallConfigRequestVariant24ValueMethod? ToEnum(string value)
        {
            return value switch
            {
                "*" => UpdateFirewallConfigRequestVariant24ValueMethod.Multiply,
                "DELETE" => UpdateFirewallConfigRequestVariant24ValueMethod.Delete,
                "GET" => UpdateFirewallConfigRequestVariant24ValueMethod.Get,
                "HEAD" => UpdateFirewallConfigRequestVariant24ValueMethod.Head,
                "OPTIONS" => UpdateFirewallConfigRequestVariant24ValueMethod.Options,
                "PATCH" => UpdateFirewallConfigRequestVariant24ValueMethod.Patch,
                "POST" => UpdateFirewallConfigRequestVariant24ValueMethod.Post,
                "PUT" => UpdateFirewallConfigRequestVariant24ValueMethod.Put,
                _ => null,
            };
        }
    }
}