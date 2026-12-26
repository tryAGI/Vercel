
#nullable enable

namespace Vercel
{
    /// <summary>
    /// What aborted the release<br/>
    /// Example: HEALTH_CHECK
    /// </summary>
    public enum GetRollingReleaseV2ResponseVariant2RollingReleaseAbortCause
    {
        /// <summary>
        ///
        /// </summary>
        Disable,
        /// <summary>
        ///
        /// </summary>
        HealthCheck,
        /// <summary>
        ///
        /// </summary>
        Rollback,
        /// <summary>
        ///
        /// </summary>
        User,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GetRollingReleaseV2ResponseVariant2RollingReleaseAbortCauseExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetRollingReleaseV2ResponseVariant2RollingReleaseAbortCause value)
        {
            return value switch
            {
                GetRollingReleaseV2ResponseVariant2RollingReleaseAbortCause.Disable => "DISABLE",
                GetRollingReleaseV2ResponseVariant2RollingReleaseAbortCause.HealthCheck => "HEALTH_CHECK",
                GetRollingReleaseV2ResponseVariant2RollingReleaseAbortCause.Rollback => "ROLLBACK",
                GetRollingReleaseV2ResponseVariant2RollingReleaseAbortCause.User => "USER",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetRollingReleaseV2ResponseVariant2RollingReleaseAbortCause? ToEnum(string value)
        {
            return value switch
            {
                "DISABLE" => GetRollingReleaseV2ResponseVariant2RollingReleaseAbortCause.Disable,
                "HEALTH_CHECK" => GetRollingReleaseV2ResponseVariant2RollingReleaseAbortCause.HealthCheck,
                "ROLLBACK" => GetRollingReleaseV2ResponseVariant2RollingReleaseAbortCause.Rollback,
                "USER" => GetRollingReleaseV2ResponseVariant2RollingReleaseAbortCause.User,
                _ => null,
            };
        }
    }
}