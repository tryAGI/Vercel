
#nullable enable

namespace Vercel
{
    /// <summary>
    /// The build machine tier included with the customer's plan. For most customers this is standard; enhanced entitlements include enhanced, while `none` means every build is billed at its purchase type.
    /// </summary>
    public enum AutoSDKShared5f5e5435cf9a15a0Variant2DefaultPurchaseType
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
        None,
        /// <summary>
        ///
        /// </summary>
        Standard,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKShared5f5e5435cf9a15a0Variant2DefaultPurchaseTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared5f5e5435cf9a15a0Variant2DefaultPurchaseType value)
        {
            return value switch
            {
                AutoSDKShared5f5e5435cf9a15a0Variant2DefaultPurchaseType.Basic => "basic",
                AutoSDKShared5f5e5435cf9a15a0Variant2DefaultPurchaseType.Enhanced => "enhanced",
                AutoSDKShared5f5e5435cf9a15a0Variant2DefaultPurchaseType.None => "none",
                AutoSDKShared5f5e5435cf9a15a0Variant2DefaultPurchaseType.Standard => "standard",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared5f5e5435cf9a15a0Variant2DefaultPurchaseType? ToEnum(string value)
        {
            return value switch
            {
                "basic" => AutoSDKShared5f5e5435cf9a15a0Variant2DefaultPurchaseType.Basic,
                "enhanced" => AutoSDKShared5f5e5435cf9a15a0Variant2DefaultPurchaseType.Enhanced,
                "none" => AutoSDKShared5f5e5435cf9a15a0Variant2DefaultPurchaseType.None,
                "standard" => AutoSDKShared5f5e5435cf9a15a0Variant2DefaultPurchaseType.Standard,
                _ => null,
            };
        }
    }
}