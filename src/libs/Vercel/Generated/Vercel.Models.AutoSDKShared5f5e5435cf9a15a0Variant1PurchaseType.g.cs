
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Machine type purchased for this build. `basic` is the 2vCPU tier, recorded so the build pipeline can detect a basic build without consulting the project.
    /// </summary>
    public enum AutoSDKShared5f5e5435cf9a15a0Variant1PurchaseType
    {
        /// <summary>
        ///
        /// </summary>
        x14cpu28gb,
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
    public static class AutoSDKShared5f5e5435cf9a15a0Variant1PurchaseTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared5f5e5435cf9a15a0Variant1PurchaseType value)
        {
            return value switch
            {
                AutoSDKShared5f5e5435cf9a15a0Variant1PurchaseType.x14cpu28gb => "14cpu-28gb",
                AutoSDKShared5f5e5435cf9a15a0Variant1PurchaseType.Basic => "basic",
                AutoSDKShared5f5e5435cf9a15a0Variant1PurchaseType.Enhanced => "enhanced",
                AutoSDKShared5f5e5435cf9a15a0Variant1PurchaseType.Standard => "standard",
                AutoSDKShared5f5e5435cf9a15a0Variant1PurchaseType.Turbo => "turbo",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared5f5e5435cf9a15a0Variant1PurchaseType? ToEnum(string value)
        {
            return value switch
            {
                "14cpu-28gb" => AutoSDKShared5f5e5435cf9a15a0Variant1PurchaseType.x14cpu28gb,
                "basic" => AutoSDKShared5f5e5435cf9a15a0Variant1PurchaseType.Basic,
                "enhanced" => AutoSDKShared5f5e5435cf9a15a0Variant1PurchaseType.Enhanced,
                "standard" => AutoSDKShared5f5e5435cf9a15a0Variant1PurchaseType.Standard,
                "turbo" => AutoSDKShared5f5e5435cf9a15a0Variant1PurchaseType.Turbo,
                _ => null,
            };
        }
    }
}