
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKSharedce6dcd5283e2d777ConnectConfigurationEnvId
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
    public static class AutoSDKSharedce6dcd5283e2d777ConnectConfigurationEnvIdExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedce6dcd5283e2d777ConnectConfigurationEnvId value)
        {
            return value switch
            {
                AutoSDKSharedce6dcd5283e2d777ConnectConfigurationEnvId.Preview => "preview",
                AutoSDKSharedce6dcd5283e2d777ConnectConfigurationEnvId.Production => "production",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedce6dcd5283e2d777ConnectConfigurationEnvId? ToEnum(string value)
        {
            return value switch
            {
                "preview" => AutoSDKSharedce6dcd5283e2d777ConnectConfigurationEnvId.Preview,
                "production" => AutoSDKSharedce6dcd5283e2d777ConnectConfigurationEnvId.Production,
                _ => null,
            };
        }
    }
}