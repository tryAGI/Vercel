
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShareda1ea6871f65f1aacDiscoveryLayout
    {
        /// <summary>
        ///
        /// </summary>
        Connect,
        /// <summary>
        ///
        /// </summary>
        Integrations,
        /// <summary>
        ///
        /// </summary>
        Kms,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKShareda1ea6871f65f1aacDiscoveryLayoutExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShareda1ea6871f65f1aacDiscoveryLayout value)
        {
            return value switch
            {
                AutoSDKShareda1ea6871f65f1aacDiscoveryLayout.Connect => "connect",
                AutoSDKShareda1ea6871f65f1aacDiscoveryLayout.Integrations => "integrations",
                AutoSDKShareda1ea6871f65f1aacDiscoveryLayout.Kms => "kms",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShareda1ea6871f65f1aacDiscoveryLayout? ToEnum(string value)
        {
            return value switch
            {
                "connect" => AutoSDKShareda1ea6871f65f1aacDiscoveryLayout.Connect,
                "integrations" => AutoSDKShareda1ea6871f65f1aacDiscoveryLayout.Integrations,
                "kms" => AutoSDKShareda1ea6871f65f1aacDiscoveryLayout.Kms,
                _ => null,
            };
        }
    }
}