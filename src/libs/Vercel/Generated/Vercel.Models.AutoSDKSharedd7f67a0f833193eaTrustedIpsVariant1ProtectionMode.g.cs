
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKSharedd7f67a0f833193eaTrustedIpsVariant1ProtectionMode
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
    public static class AutoSDKSharedd7f67a0f833193eaTrustedIpsVariant1ProtectionModeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedd7f67a0f833193eaTrustedIpsVariant1ProtectionMode value)
        {
            return value switch
            {
                AutoSDKSharedd7f67a0f833193eaTrustedIpsVariant1ProtectionMode.Additional => "additional",
                AutoSDKSharedd7f67a0f833193eaTrustedIpsVariant1ProtectionMode.Exclusive => "exclusive",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedd7f67a0f833193eaTrustedIpsVariant1ProtectionMode? ToEnum(string value)
        {
            return value switch
            {
                "additional" => AutoSDKSharedd7f67a0f833193eaTrustedIpsVariant1ProtectionMode.Additional,
                "exclusive" => AutoSDKSharedd7f67a0f833193eaTrustedIpsVariant1ProtectionMode.Exclusive,
                _ => null,
            };
        }
    }
}