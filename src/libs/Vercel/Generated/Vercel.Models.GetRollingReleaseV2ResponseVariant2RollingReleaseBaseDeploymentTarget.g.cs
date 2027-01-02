
#nullable enable

namespace Vercel
{
    /// <summary>
    /// If defined, either `staging` if a staging alias in the format `&lt;project&gt;.&lt;team&gt;.now.sh` was assigned upon creation, or `production` if the aliases from `alias` were assigned. `null` value indicates the "preview" deployment.<br/>
    /// Example: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
    /// </summary>
    public enum GetRollingReleaseV2ResponseVariant2RollingReleaseBaseDeploymentTarget
    {
        /// <summary>
        ///
        /// </summary>
        Production,
        /// <summary>
        ///
        /// </summary>
        Staging,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GetRollingReleaseV2ResponseVariant2RollingReleaseBaseDeploymentTargetExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetRollingReleaseV2ResponseVariant2RollingReleaseBaseDeploymentTarget value)
        {
            return value switch
            {
                GetRollingReleaseV2ResponseVariant2RollingReleaseBaseDeploymentTarget.Production => "production",
                GetRollingReleaseV2ResponseVariant2RollingReleaseBaseDeploymentTarget.Staging => "staging",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetRollingReleaseV2ResponseVariant2RollingReleaseBaseDeploymentTarget? ToEnum(string value)
        {
            return value switch
            {
                "production" => GetRollingReleaseV2ResponseVariant2RollingReleaseBaseDeploymentTarget.Production,
                "staging" => GetRollingReleaseV2ResponseVariant2RollingReleaseBaseDeploymentTarget.Staging,
                _ => null,
            };
        }
    }
}