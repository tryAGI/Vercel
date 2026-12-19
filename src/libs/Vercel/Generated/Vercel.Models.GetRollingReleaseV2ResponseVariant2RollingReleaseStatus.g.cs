
#nullable enable

namespace Vercel
{
    /// <summary>
    /// The release's status. `PROMOTING` means the last stage passed and the target deployment is being promoted to production<br/>
    /// Example: ACTIVE
    /// </summary>
    public enum GetRollingReleaseV2ResponseVariant2RollingReleaseStatus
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
        /// <summary>
        ///
        /// </summary>
        Promoting,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GetRollingReleaseV2ResponseVariant2RollingReleaseStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetRollingReleaseV2ResponseVariant2RollingReleaseStatus value)
        {
            return value switch
            {
                GetRollingReleaseV2ResponseVariant2RollingReleaseStatus.Aborted => "ABORTED",
                GetRollingReleaseV2ResponseVariant2RollingReleaseStatus.Active => "ACTIVE",
                GetRollingReleaseV2ResponseVariant2RollingReleaseStatus.Complete => "COMPLETE",
                GetRollingReleaseV2ResponseVariant2RollingReleaseStatus.Promoting => "PROMOTING",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetRollingReleaseV2ResponseVariant2RollingReleaseStatus? ToEnum(string value)
        {
            return value switch
            {
                "ABORTED" => GetRollingReleaseV2ResponseVariant2RollingReleaseStatus.Aborted,
                "ACTIVE" => GetRollingReleaseV2ResponseVariant2RollingReleaseStatus.Active,
                "COMPLETE" => GetRollingReleaseV2ResponseVariant2RollingReleaseStatus.Complete,
                "PROMOTING" => GetRollingReleaseV2ResponseVariant2RollingReleaseStatus.Promoting,
                _ => null,
            };
        }
    }
}