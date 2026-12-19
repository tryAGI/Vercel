
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKSharedf4ec371acca0a7c9TrustedIpsVariant1ProtectionMode
    {
        /// <summary>
        ///
        /// </summary>
        Additional,
        /// <summary>
        ///
        /// </summary>
        Exclusive,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKSharedf4ec371acca0a7c9TrustedIpsVariant1ProtectionModeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedf4ec371acca0a7c9TrustedIpsVariant1ProtectionMode value)
        {
            return value switch
            {
                AutoSDKSharedf4ec371acca0a7c9TrustedIpsVariant1ProtectionMode.Additional => "additional",
                AutoSDKSharedf4ec371acca0a7c9TrustedIpsVariant1ProtectionMode.Exclusive => "exclusive",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedf4ec371acca0a7c9TrustedIpsVariant1ProtectionMode? ToEnum(string value)
        {
            return value switch
            {
                "additional" => AutoSDKSharedf4ec371acca0a7c9TrustedIpsVariant1ProtectionMode.Additional,
                "exclusive" => AutoSDKSharedf4ec371acca0a7c9TrustedIpsVariant1ProtectionMode.Exclusive,
                _ => null,
            };
        }
    }
}