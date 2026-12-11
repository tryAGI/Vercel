
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared1be57e82fc20ba42Status
    {
        /// <summary>
        ///
        /// </summary>
        Disabled,
        /// <summary>
        ///
        /// </summary>
        Enabled,
        /// <summary>
        ///
        /// </summary>
        Errored,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKShared1be57e82fc20ba42StatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared1be57e82fc20ba42Status value)
        {
            return value switch
            {
                AutoSDKShared1be57e82fc20ba42Status.Disabled => "disabled",
                AutoSDKShared1be57e82fc20ba42Status.Enabled => "enabled",
                AutoSDKShared1be57e82fc20ba42Status.Errored => "errored",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared1be57e82fc20ba42Status? ToEnum(string value)
        {
            return value switch
            {
                "disabled" => AutoSDKShared1be57e82fc20ba42Status.Disabled,
                "enabled" => AutoSDKShared1be57e82fc20ba42Status.Enabled,
                "errored" => AutoSDKShared1be57e82fc20ba42Status.Errored,
                _ => null,
            };
        }
    }
}