
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared1be57e82fc20ba42DisabledReason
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
    public static class AutoSDKShared1be57e82fc20ba42DisabledReasonExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared1be57e82fc20ba42DisabledReason value)
        {
            return value switch
            {
                AutoSDKShared1be57e82fc20ba42DisabledReason.AccountPlanDowngrade => "account-plan-downgrade",
                AutoSDKShared1be57e82fc20ba42DisabledReason.AutoPausedDeliveryErrors => "auto-paused-delivery-errors",
                AutoSDKShared1be57e82fc20ba42DisabledReason.DisabledByAdmin => "disabled-by-admin",
                AutoSDKShared1be57e82fc20ba42DisabledReason.DisabledByOwner => "disabled-by-owner",
                AutoSDKShared1be57e82fc20ba42DisabledReason.FeatureNotAvailable => "feature-not-available",
                AutoSDKShared1be57e82fc20ba42DisabledReason.LimitsExceeded => "limits-exceeded",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared1be57e82fc20ba42DisabledReason? ToEnum(string value)
        {
            return value switch
            {
                "account-plan-downgrade" => AutoSDKShared1be57e82fc20ba42DisabledReason.AccountPlanDowngrade,
                "auto-paused-delivery-errors" => AutoSDKShared1be57e82fc20ba42DisabledReason.AutoPausedDeliveryErrors,
                "disabled-by-admin" => AutoSDKShared1be57e82fc20ba42DisabledReason.DisabledByAdmin,
                "disabled-by-owner" => AutoSDKShared1be57e82fc20ba42DisabledReason.DisabledByOwner,
                "feature-not-available" => AutoSDKShared1be57e82fc20ba42DisabledReason.FeatureNotAvailable,
                "limits-exceeded" => AutoSDKShared1be57e82fc20ba42DisabledReason.LimitsExceeded,
                _ => null,
            };
        }
    }
}