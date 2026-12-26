
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKSharedbfbe704ae2498be6DisabledReason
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
    public static class AutoSDKSharedbfbe704ae2498be6DisabledReasonExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedbfbe704ae2498be6DisabledReason value)
        {
            return value switch
            {
                AutoSDKSharedbfbe704ae2498be6DisabledReason.AccountPlanDowngrade => "account-plan-downgrade",
                AutoSDKSharedbfbe704ae2498be6DisabledReason.AutoPausedDeliveryErrors => "auto-paused-delivery-errors",
                AutoSDKSharedbfbe704ae2498be6DisabledReason.DisabledByAdmin => "disabled-by-admin",
                AutoSDKSharedbfbe704ae2498be6DisabledReason.DisabledByOwner => "disabled-by-owner",
                AutoSDKSharedbfbe704ae2498be6DisabledReason.FeatureNotAvailable => "feature-not-available",
                AutoSDKSharedbfbe704ae2498be6DisabledReason.LimitsExceeded => "limits-exceeded",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedbfbe704ae2498be6DisabledReason? ToEnum(string value)
        {
            return value switch
            {
                "account-plan-downgrade" => AutoSDKSharedbfbe704ae2498be6DisabledReason.AccountPlanDowngrade,
                "auto-paused-delivery-errors" => AutoSDKSharedbfbe704ae2498be6DisabledReason.AutoPausedDeliveryErrors,
                "disabled-by-admin" => AutoSDKSharedbfbe704ae2498be6DisabledReason.DisabledByAdmin,
                "disabled-by-owner" => AutoSDKSharedbfbe704ae2498be6DisabledReason.DisabledByOwner,
                "feature-not-available" => AutoSDKSharedbfbe704ae2498be6DisabledReason.FeatureNotAvailable,
                "limits-exceeded" => AutoSDKSharedbfbe704ae2498be6DisabledReason.LimitsExceeded,
                _ => null,
            };
        }
    }
}