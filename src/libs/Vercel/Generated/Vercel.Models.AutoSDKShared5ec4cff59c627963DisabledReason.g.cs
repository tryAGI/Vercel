
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared5ec4cff59c627963DisabledReason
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
    public static class AutoSDKShared5ec4cff59c627963DisabledReasonExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared5ec4cff59c627963DisabledReason value)
        {
            return value switch
            {
                AutoSDKShared5ec4cff59c627963DisabledReason.AccountPlanDowngrade => "account-plan-downgrade",
                AutoSDKShared5ec4cff59c627963DisabledReason.AutoPausedDeliveryErrors => "auto-paused-delivery-errors",
                AutoSDKShared5ec4cff59c627963DisabledReason.DisabledByAdmin => "disabled-by-admin",
                AutoSDKShared5ec4cff59c627963DisabledReason.DisabledByOwner => "disabled-by-owner",
                AutoSDKShared5ec4cff59c627963DisabledReason.FeatureNotAvailable => "feature-not-available",
                AutoSDKShared5ec4cff59c627963DisabledReason.LimitsExceeded => "limits-exceeded",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared5ec4cff59c627963DisabledReason? ToEnum(string value)
        {
            return value switch
            {
                "account-plan-downgrade" => AutoSDKShared5ec4cff59c627963DisabledReason.AccountPlanDowngrade,
                "auto-paused-delivery-errors" => AutoSDKShared5ec4cff59c627963DisabledReason.AutoPausedDeliveryErrors,
                "disabled-by-admin" => AutoSDKShared5ec4cff59c627963DisabledReason.DisabledByAdmin,
                "disabled-by-owner" => AutoSDKShared5ec4cff59c627963DisabledReason.DisabledByOwner,
                "feature-not-available" => AutoSDKShared5ec4cff59c627963DisabledReason.FeatureNotAvailable,
                "limits-exceeded" => AutoSDKShared5ec4cff59c627963DisabledReason.LimitsExceeded,
                _ => null,
            };
        }
    }
}