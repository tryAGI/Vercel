
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared1be57e82fc20ba42FilterV2FilterVariant1DeploymentEnvironment
    {
        /// <summary>
        ///
        /// </summary>
        Preview,
        /// <summary>
        ///
        /// </summary>
        Production,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKShared1be57e82fc20ba42FilterV2FilterVariant1DeploymentEnvironmentExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared1be57e82fc20ba42FilterV2FilterVariant1DeploymentEnvironment value)
        {
            return value switch
            {
                AutoSDKShared1be57e82fc20ba42FilterV2FilterVariant1DeploymentEnvironment.Preview => "preview",
                AutoSDKShared1be57e82fc20ba42FilterV2FilterVariant1DeploymentEnvironment.Production => "production",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared1be57e82fc20ba42FilterV2FilterVariant1DeploymentEnvironment? ToEnum(string value)
        {
            return value switch
            {
                "preview" => AutoSDKShared1be57e82fc20ba42FilterV2FilterVariant1DeploymentEnvironment.Preview,
                "production" => AutoSDKShared1be57e82fc20ba42FilterV2FilterVariant1DeploymentEnvironment.Production,
                _ => null,
            };
        }
    }
}