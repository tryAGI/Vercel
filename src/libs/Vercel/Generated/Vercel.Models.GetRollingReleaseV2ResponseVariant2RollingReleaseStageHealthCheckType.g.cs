
#nullable enable

namespace Vercel
{
    /// <summary>
    /// What the check compares between the canary and the base<br/>
    /// Example: error-rate-5xx
    /// </summary>
    public enum GetRollingReleaseV2ResponseVariant2RollingReleaseStageHealthCheckType
    {
        /// <summary>
        ///
        /// </summary>
        ErrorRate5xx,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GetRollingReleaseV2ResponseVariant2RollingReleaseStageHealthCheckTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetRollingReleaseV2ResponseVariant2RollingReleaseStageHealthCheckType value)
        {
            return value switch
            {
                GetRollingReleaseV2ResponseVariant2RollingReleaseStageHealthCheckType.ErrorRate5xx => "error-rate-5xx",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetRollingReleaseV2ResponseVariant2RollingReleaseStageHealthCheckType? ToEnum(string value)
        {
            return value switch
            {
                "error-rate-5xx" => GetRollingReleaseV2ResponseVariant2RollingReleaseStageHealthCheckType.ErrorRate5xx,
                _ => null,
            };
        }
    }
}