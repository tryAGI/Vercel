
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared99ce5db9addb5a0bDisabledReason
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
    public static class AutoSDKShared99ce5db9addb5a0bDisabledReasonExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared99ce5db9addb5a0bDisabledReason value)
        {
            return value switch
            {
                AutoSDKShared99ce5db9addb5a0bDisabledReason.AccountPlanDowngrade => "account-plan-downgrade",
                AutoSDKShared99ce5db9addb5a0bDisabledReason.AutoPausedDeliveryErrors => "auto-paused-delivery-errors",
                AutoSDKShared99ce5db9addb5a0bDisabledReason.DisabledByAdmin => "disabled-by-admin",
                AutoSDKShared99ce5db9addb5a0bDisabledReason.DisabledByOwner => "disabled-by-owner",
                AutoSDKShared99ce5db9addb5a0bDisabledReason.FeatureNotAvailable => "feature-not-available",
                AutoSDKShared99ce5db9addb5a0bDisabledReason.LimitsExceeded => "limits-exceeded",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared99ce5db9addb5a0bDisabledReason? ToEnum(string value)
        {
            return value switch
            {
                "account-plan-downgrade" => AutoSDKShared99ce5db9addb5a0bDisabledReason.AccountPlanDowngrade,
                "auto-paused-delivery-errors" => AutoSDKShared99ce5db9addb5a0bDisabledReason.AutoPausedDeliveryErrors,
                "disabled-by-admin" => AutoSDKShared99ce5db9addb5a0bDisabledReason.DisabledByAdmin,
                "disabled-by-owner" => AutoSDKShared99ce5db9addb5a0bDisabledReason.DisabledByOwner,
                "feature-not-available" => AutoSDKShared99ce5db9addb5a0bDisabledReason.FeatureNotAvailable,
                "limits-exceeded" => AutoSDKShared99ce5db9addb5a0bDisabledReason.LimitsExceeded,
                _ => null,
            };
        }
    }
}