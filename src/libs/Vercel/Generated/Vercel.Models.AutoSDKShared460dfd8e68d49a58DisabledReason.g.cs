
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared460dfd8e68d49a58DisabledReason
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
    public static class AutoSDKShared460dfd8e68d49a58DisabledReasonExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared460dfd8e68d49a58DisabledReason value)
        {
            return value switch
            {
                AutoSDKShared460dfd8e68d49a58DisabledReason.AccountPlanDowngrade => "account-plan-downgrade",
                AutoSDKShared460dfd8e68d49a58DisabledReason.AutoPausedDeliveryErrors => "auto-paused-delivery-errors",
                AutoSDKShared460dfd8e68d49a58DisabledReason.DisabledByAdmin => "disabled-by-admin",
                AutoSDKShared460dfd8e68d49a58DisabledReason.DisabledByOwner => "disabled-by-owner",
                AutoSDKShared460dfd8e68d49a58DisabledReason.FeatureNotAvailable => "feature-not-available",
                AutoSDKShared460dfd8e68d49a58DisabledReason.LimitsExceeded => "limits-exceeded",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared460dfd8e68d49a58DisabledReason? ToEnum(string value)
        {
            return value switch
            {
                "account-plan-downgrade" => AutoSDKShared460dfd8e68d49a58DisabledReason.AccountPlanDowngrade,
                "auto-paused-delivery-errors" => AutoSDKShared460dfd8e68d49a58DisabledReason.AutoPausedDeliveryErrors,
                "disabled-by-admin" => AutoSDKShared460dfd8e68d49a58DisabledReason.DisabledByAdmin,
                "disabled-by-owner" => AutoSDKShared460dfd8e68d49a58DisabledReason.DisabledByOwner,
                "feature-not-available" => AutoSDKShared460dfd8e68d49a58DisabledReason.FeatureNotAvailable,
                "limits-exceeded" => AutoSDKShared460dfd8e68d49a58DisabledReason.LimitsExceeded,
                _ => null,
            };
        }
    }
}