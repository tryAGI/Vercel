
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKSharedaeb603b44053f54cDisabledReason
    {
        /// <summary>
        ///
        /// </summary>
        AccountPlanDowngrade,
        /// <summary>
        ///
        /// </summary>
        AutoPausedDeliveryErrors,
        /// <summary>
        ///
        /// </summary>
        DisabledByAdmin,
        /// <summary>
        ///
        /// </summary>
        DisabledByOwner,
        /// <summary>
        ///
        /// </summary>
        FeatureNotAvailable,
        /// <summary>
        ///
        /// </summary>
        LimitsExceeded,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKSharedaeb603b44053f54cDisabledReasonExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedaeb603b44053f54cDisabledReason value)
        {
            return value switch
            {
                AutoSDKSharedaeb603b44053f54cDisabledReason.AccountPlanDowngrade => "account-plan-downgrade",
                AutoSDKSharedaeb603b44053f54cDisabledReason.AutoPausedDeliveryErrors => "auto-paused-delivery-errors",
                AutoSDKSharedaeb603b44053f54cDisabledReason.DisabledByAdmin => "disabled-by-admin",
                AutoSDKSharedaeb603b44053f54cDisabledReason.DisabledByOwner => "disabled-by-owner",
                AutoSDKSharedaeb603b44053f54cDisabledReason.FeatureNotAvailable => "feature-not-available",
                AutoSDKSharedaeb603b44053f54cDisabledReason.LimitsExceeded => "limits-exceeded",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedaeb603b44053f54cDisabledReason? ToEnum(string value)
        {
            return value switch
            {
                "account-plan-downgrade" => AutoSDKSharedaeb603b44053f54cDisabledReason.AccountPlanDowngrade,
                "auto-paused-delivery-errors" => AutoSDKSharedaeb603b44053f54cDisabledReason.AutoPausedDeliveryErrors,
                "disabled-by-admin" => AutoSDKSharedaeb603b44053f54cDisabledReason.DisabledByAdmin,
                "disabled-by-owner" => AutoSDKSharedaeb603b44053f54cDisabledReason.DisabledByOwner,
                "feature-not-available" => AutoSDKSharedaeb603b44053f54cDisabledReason.FeatureNotAvailable,
                "limits-exceeded" => AutoSDKSharedaeb603b44053f54cDisabledReason.LimitsExceeded,
                _ => null,
            };
        }
    }
}