
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKSharedf1ca910b1cbfa70dTrustedIpsVariant1ProtectionMode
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
    public static class AutoSDKSharedf1ca910b1cbfa70dTrustedIpsVariant1ProtectionModeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedf1ca910b1cbfa70dTrustedIpsVariant1ProtectionMode value)
        {
            return value switch
            {
                AutoSDKSharedf1ca910b1cbfa70dTrustedIpsVariant1ProtectionMode.Additional => "additional",
                AutoSDKSharedf1ca910b1cbfa70dTrustedIpsVariant1ProtectionMode.Exclusive => "exclusive",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedf1ca910b1cbfa70dTrustedIpsVariant1ProtectionMode? ToEnum(string value)
        {
            return value switch
            {
                "additional" => AutoSDKSharedf1ca910b1cbfa70dTrustedIpsVariant1ProtectionMode.Additional,
                "exclusive" => AutoSDKSharedf1ca910b1cbfa70dTrustedIpsVariant1ProtectionMode.Exclusive,
                _ => null,
            };
        }
    }
}