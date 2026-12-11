
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared57a368271f301217DisabledReason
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
    public static class AutoSDKShared57a368271f301217DisabledReasonExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared57a368271f301217DisabledReason value)
        {
            return value switch
            {
                AutoSDKShared57a368271f301217DisabledReason.AccountPlanDowngrade => "account-plan-downgrade",
                AutoSDKShared57a368271f301217DisabledReason.AutoPausedDeliveryErrors => "auto-paused-delivery-errors",
                AutoSDKShared57a368271f301217DisabledReason.DisabledByAdmin => "disabled-by-admin",
                AutoSDKShared57a368271f301217DisabledReason.DisabledByOwner => "disabled-by-owner",
                AutoSDKShared57a368271f301217DisabledReason.FeatureNotAvailable => "feature-not-available",
                AutoSDKShared57a368271f301217DisabledReason.LimitsExceeded => "limits-exceeded",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared57a368271f301217DisabledReason? ToEnum(string value)
        {
            return value switch
            {
                "account-plan-downgrade" => AutoSDKShared57a368271f301217DisabledReason.AccountPlanDowngrade,
                "auto-paused-delivery-errors" => AutoSDKShared57a368271f301217DisabledReason.AutoPausedDeliveryErrors,
                "disabled-by-admin" => AutoSDKShared57a368271f301217DisabledReason.DisabledByAdmin,
                "disabled-by-owner" => AutoSDKShared57a368271f301217DisabledReason.DisabledByOwner,
                "feature-not-available" => AutoSDKShared57a368271f301217DisabledReason.FeatureNotAvailable,
                "limits-exceeded" => AutoSDKShared57a368271f301217DisabledReason.LimitsExceeded,
                _ => null,
            };
        }
    }
}