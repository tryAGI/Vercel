
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKSharedce6dcd5283e2d777TrustedIpsVariant1ProtectionMode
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
    public static class AutoSDKSharedce6dcd5283e2d777TrustedIpsVariant1ProtectionModeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedce6dcd5283e2d777TrustedIpsVariant1ProtectionMode value)
        {
            return value switch
            {
                AutoSDKSharedce6dcd5283e2d777TrustedIpsVariant1ProtectionMode.Additional => "additional",
                AutoSDKSharedce6dcd5283e2d777TrustedIpsVariant1ProtectionMode.Exclusive => "exclusive",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedce6dcd5283e2d777TrustedIpsVariant1ProtectionMode? ToEnum(string value)
        {
            return value switch
            {
                "additional" => AutoSDKSharedce6dcd5283e2d777TrustedIpsVariant1ProtectionMode.Additional,
                "exclusive" => AutoSDKSharedce6dcd5283e2d777TrustedIpsVariant1ProtectionMode.Exclusive,
                _ => null,
            };
        }
    }
}