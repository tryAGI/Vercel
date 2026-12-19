
#nullable enable

namespace Vercel
{
    /// <summary>
    /// The current state of the rolling release<br/>
    /// Example: ACTIVE
    /// </summary>
    public enum GetRollingReleaseV2ResponseVariant1RollingReleaseState
    {
        /// <summary>
        ///
        /// </summary>
        Aborted,
        /// <summary>
        ///
        /// </summary>
        Active,
        /// <summary>
        ///
        /// </summary>
        Complete,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GetRollingReleaseV2ResponseVariant1RollingReleaseStateExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetRollingReleaseV2ResponseVariant1RollingReleaseState value)
        {
            return value switch
            {
                GetRollingReleaseV2ResponseVariant1RollingReleaseState.Aborted => "ABORTED",
                GetRollingReleaseV2ResponseVariant1RollingReleaseState.Active => "ACTIVE",
                GetRollingReleaseV2ResponseVariant1RollingReleaseState.Complete => "COMPLETE",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetRollingReleaseV2ResponseVariant1RollingReleaseState? ToEnum(string value)
        {
            return value switch
            {
                "ABORTED" => GetRollingReleaseV2ResponseVariant1RollingReleaseState.Aborted,
                "ACTIVE" => GetRollingReleaseV2ResponseVariant1RollingReleaseState.Active,
                "COMPLETE" => GetRollingReleaseV2ResponseVariant1RollingReleaseState.Complete,
                _ => null,
            };
        }
    }
}