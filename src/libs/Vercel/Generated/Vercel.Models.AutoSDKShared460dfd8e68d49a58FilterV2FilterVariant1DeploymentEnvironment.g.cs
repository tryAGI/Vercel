
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared460dfd8e68d49a58FilterV2FilterVariant1DeploymentEnvironment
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
    public static class AutoSDKShared460dfd8e68d49a58FilterV2FilterVariant1DeploymentEnvironmentExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared460dfd8e68d49a58FilterV2FilterVariant1DeploymentEnvironment value)
        {
            return value switch
            {
                AutoSDKShared460dfd8e68d49a58FilterV2FilterVariant1DeploymentEnvironment.Preview => "preview",
                AutoSDKShared460dfd8e68d49a58FilterV2FilterVariant1DeploymentEnvironment.Production => "production",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared460dfd8e68d49a58FilterV2FilterVariant1DeploymentEnvironment? ToEnum(string value)
        {
            return value switch
            {
                "preview" => AutoSDKShared460dfd8e68d49a58FilterV2FilterVariant1DeploymentEnvironment.Preview,
                "production" => AutoSDKShared460dfd8e68d49a58FilterV2FilterVariant1DeploymentEnvironment.Production,
                _ => null,
            };
        }
    }
}