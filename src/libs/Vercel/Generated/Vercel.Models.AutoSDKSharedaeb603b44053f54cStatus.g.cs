
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKSharedaeb603b44053f54cStatus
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
    public static class AutoSDKSharedaeb603b44053f54cStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedaeb603b44053f54cStatus value)
        {
            return value switch
            {
                AutoSDKSharedaeb603b44053f54cStatus.Disabled => "disabled",
                AutoSDKSharedaeb603b44053f54cStatus.Enabled => "enabled",
                AutoSDKSharedaeb603b44053f54cStatus.Errored => "errored",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedaeb603b44053f54cStatus? ToEnum(string value)
        {
            return value switch
            {
                "disabled" => AutoSDKSharedaeb603b44053f54cStatus.Disabled,
                "enabled" => AutoSDKSharedaeb603b44053f54cStatus.Enabled,
                "errored" => AutoSDKSharedaeb603b44053f54cStatus.Errored,
                _ => null,
            };
        }
    }
}