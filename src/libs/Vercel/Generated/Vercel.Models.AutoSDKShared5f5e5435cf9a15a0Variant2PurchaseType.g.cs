
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Machine type purchased for this build.
    /// </summary>
    public enum AutoSDKShared5f5e5435cf9a15a0Variant2PurchaseType
    {
        /// <summary>
        ///
        /// </summary>
        Basic,
        /// <summary>
        ///
        /// </summary>
        Enhanced,
        /// <summary>
        ///
        /// </summary>
        Standard,
        /// <summary>
        ///
        /// </summary>
        Turbo,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKShared5f5e5435cf9a15a0Variant2PurchaseTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared5f5e5435cf9a15a0Variant2PurchaseType value)
        {
            return value switch
            {
                AutoSDKShared5f5e5435cf9a15a0Variant2PurchaseType.Basic => "basic",
                AutoSDKShared5f5e5435cf9a15a0Variant2PurchaseType.Enhanced => "enhanced",
                AutoSDKShared5f5e5435cf9a15a0Variant2PurchaseType.Standard => "standard",
                AutoSDKShared5f5e5435cf9a15a0Variant2PurchaseType.Turbo => "turbo",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared5f5e5435cf9a15a0Variant2PurchaseType? ToEnum(string value)
        {
            return value switch
            {
                "basic" => AutoSDKShared5f5e5435cf9a15a0Variant2PurchaseType.Basic,
                "enhanced" => AutoSDKShared5f5e5435cf9a15a0Variant2PurchaseType.Enhanced,
                "standard" => AutoSDKShared5f5e5435cf9a15a0Variant2PurchaseType.Standard,
                "turbo" => AutoSDKShared5f5e5435cf9a15a0Variant2PurchaseType.Turbo,
                _ => null,
            };
        }
    }
}