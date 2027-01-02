
#nullable enable

namespace Vercel
{
    /// <summary>
    /// The run's outcome<br/>
    /// Example: PASS
    /// </summary>
    public enum GetRollingReleaseHealthChecksResponseHealthCheckResult
    {
        /// <summary>
        ///
        /// </summary>
        Fail,
        /// <summary>
        ///
        /// </summary>
        Inconclusive,
        /// <summary>
        ///
        /// </summary>
        Pass,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GetRollingReleaseHealthChecksResponseHealthCheckResultExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetRollingReleaseHealthChecksResponseHealthCheckResult value)
        {
            return value switch
            {
                GetRollingReleaseHealthChecksResponseHealthCheckResult.Fail => "FAIL",
                GetRollingReleaseHealthChecksResponseHealthCheckResult.Inconclusive => "INCONCLUSIVE",
                GetRollingReleaseHealthChecksResponseHealthCheckResult.Pass => "PASS",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetRollingReleaseHealthChecksResponseHealthCheckResult? ToEnum(string value)
        {
            return value switch
            {
                "FAIL" => GetRollingReleaseHealthChecksResponseHealthCheckResult.Fail,
                "INCONCLUSIVE" => GetRollingReleaseHealthChecksResponseHealthCheckResult.Inconclusive,
                "PASS" => GetRollingReleaseHealthChecksResponseHealthCheckResult.Pass,
                _ => null,
            };
        }
    }
}