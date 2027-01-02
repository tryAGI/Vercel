
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum GetUrlProtectionBypassResponseProtectionBypassScope
    {
        /// <summary>
        ///
        /// </summary>
        ShareableLink,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GetUrlProtectionBypassResponseProtectionBypassScopeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetUrlProtectionBypassResponseProtectionBypassScope value)
        {
            return value switch
            {
                GetUrlProtectionBypassResponseProtectionBypassScope.ShareableLink => "shareable-link",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetUrlProtectionBypassResponseProtectionBypassScope? ToEnum(string value)
        {
            return value switch
            {
                "shareable-link" => GetUrlProtectionBypassResponseProtectionBypassScope.ShareableLink,
                _ => null,
            };
        }
    }
}