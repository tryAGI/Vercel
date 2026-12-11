
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum UpdateFirewallConfigRequestVariant23ValueMethod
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
    public static class UpdateFirewallConfigRequestVariant23ValueMethodExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this UpdateFirewallConfigRequestVariant23ValueMethod value)
        {
            return value switch
            {
                UpdateFirewallConfigRequestVariant23ValueMethod.Multiply => "*",
                UpdateFirewallConfigRequestVariant23ValueMethod.Delete => "DELETE",
                UpdateFirewallConfigRequestVariant23ValueMethod.Get => "GET",
                UpdateFirewallConfigRequestVariant23ValueMethod.Head => "HEAD",
                UpdateFirewallConfigRequestVariant23ValueMethod.Options => "OPTIONS",
                UpdateFirewallConfigRequestVariant23ValueMethod.Patch => "PATCH",
                UpdateFirewallConfigRequestVariant23ValueMethod.Post => "POST",
                UpdateFirewallConfigRequestVariant23ValueMethod.Put => "PUT",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static UpdateFirewallConfigRequestVariant23ValueMethod? ToEnum(string value)
        {
            return value switch
            {
                "*" => UpdateFirewallConfigRequestVariant23ValueMethod.Multiply,
                "DELETE" => UpdateFirewallConfigRequestVariant23ValueMethod.Delete,
                "GET" => UpdateFirewallConfigRequestVariant23ValueMethod.Get,
                "HEAD" => UpdateFirewallConfigRequestVariant23ValueMethod.Head,
                "OPTIONS" => UpdateFirewallConfigRequestVariant23ValueMethod.Options,
                "PATCH" => UpdateFirewallConfigRequestVariant23ValueMethod.Patch,
                "POST" => UpdateFirewallConfigRequestVariant23ValueMethod.Post,
                "PUT" => UpdateFirewallConfigRequestVariant23ValueMethod.Put,
                _ => null,
            };
        }
    }
}