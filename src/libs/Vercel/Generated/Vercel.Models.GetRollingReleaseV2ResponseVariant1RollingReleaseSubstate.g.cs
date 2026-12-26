
#nullable enable

namespace Vercel
{
    /// <summary>
    /// When set to `PAUSED`, the rollout is frozen at the current percentage until continued.
    /// </summary>
    public enum GetRollingReleaseV2ResponseVariant1RollingReleaseSubstate
    {
        /// <summary>
        ///
        /// </summary>
        Paused,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GetRollingReleaseV2ResponseVariant1RollingReleaseSubstateExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetRollingReleaseV2ResponseVariant1RollingReleaseSubstate value)
        {
            return value switch
            {
                GetRollingReleaseV2ResponseVariant1RollingReleaseSubstate.Paused => "PAUSED",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetRollingReleaseV2ResponseVariant1RollingReleaseSubstate? ToEnum(string value)
        {
            return value switch
            {
                "PAUSED" => GetRollingReleaseV2ResponseVariant1RollingReleaseSubstate.Paused,
                _ => null,
            };
        }
    }
}