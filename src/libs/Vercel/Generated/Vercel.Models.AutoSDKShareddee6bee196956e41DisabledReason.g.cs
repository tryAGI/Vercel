
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShareddee6bee196956e41DisabledReason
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
    public static class AutoSDKShareddee6bee196956e41DisabledReasonExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShareddee6bee196956e41DisabledReason value)
        {
            return value switch
            {
                AutoSDKShareddee6bee196956e41DisabledReason.AccountPlanDowngrade => "account-plan-downgrade",
                AutoSDKShareddee6bee196956e41DisabledReason.AutoPausedDeliveryErrors => "auto-paused-delivery-errors",
                AutoSDKShareddee6bee196956e41DisabledReason.DisabledByAdmin => "disabled-by-admin",
                AutoSDKShareddee6bee196956e41DisabledReason.DisabledByOwner => "disabled-by-owner",
                AutoSDKShareddee6bee196956e41DisabledReason.FeatureNotAvailable => "feature-not-available",
                AutoSDKShareddee6bee196956e41DisabledReason.LimitsExceeded => "limits-exceeded",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShareddee6bee196956e41DisabledReason? ToEnum(string value)
        {
            return value switch
            {
                "account-plan-downgrade" => AutoSDKShareddee6bee196956e41DisabledReason.AccountPlanDowngrade,
                "auto-paused-delivery-errors" => AutoSDKShareddee6bee196956e41DisabledReason.AutoPausedDeliveryErrors,
                "disabled-by-admin" => AutoSDKShareddee6bee196956e41DisabledReason.DisabledByAdmin,
                "disabled-by-owner" => AutoSDKShareddee6bee196956e41DisabledReason.DisabledByOwner,
                "feature-not-available" => AutoSDKShareddee6bee196956e41DisabledReason.FeatureNotAvailable,
                "limits-exceeded" => AutoSDKShareddee6bee196956e41DisabledReason.LimitsExceeded,
                _ => null,
            };
        }
    }
}