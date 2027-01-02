
#nullable enable

namespace Vercel
{
    /// <summary>
    /// What the run led the release to do<br/>
    /// Example: CONTINUE
    /// </summary>
    public enum GetRollingReleaseHealthChecksResponseHealthCheckDecision
    {
        /// <summary>
        ///
        /// </summary>
        Abort,
        /// <summary>
        ///
        /// </summary>
        Advance,
        /// <summary>
        ///
        /// </summary>
        Continue,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GetRollingReleaseHealthChecksResponseHealthCheckDecisionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetRollingReleaseHealthChecksResponseHealthCheckDecision value)
        {
            return value switch
            {
                GetRollingReleaseHealthChecksResponseHealthCheckDecision.Abort => "ABORT",
                GetRollingReleaseHealthChecksResponseHealthCheckDecision.Advance => "ADVANCE",
                GetRollingReleaseHealthChecksResponseHealthCheckDecision.Continue => "CONTINUE",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetRollingReleaseHealthChecksResponseHealthCheckDecision? ToEnum(string value)
        {
            return value switch
            {
                "ABORT" => GetRollingReleaseHealthChecksResponseHealthCheckDecision.Abort,
                "ADVANCE" => GetRollingReleaseHealthChecksResponseHealthCheckDecision.Advance,
                "CONTINUE" => GetRollingReleaseHealthChecksResponseHealthCheckDecision.Continue,
                _ => null,
            };
        }
    }
}