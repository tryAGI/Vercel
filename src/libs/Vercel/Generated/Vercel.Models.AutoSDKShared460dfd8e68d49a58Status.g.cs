
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared460dfd8e68d49a58Status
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
    public static class AutoSDKShared460dfd8e68d49a58StatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared460dfd8e68d49a58Status value)
        {
            return value switch
            {
                AutoSDKShared460dfd8e68d49a58Status.Disabled => "disabled",
                AutoSDKShared460dfd8e68d49a58Status.Enabled => "enabled",
                AutoSDKShared460dfd8e68d49a58Status.Errored => "errored",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared460dfd8e68d49a58Status? ToEnum(string value)
        {
            return value switch
            {
                "disabled" => AutoSDKShared460dfd8e68d49a58Status.Disabled,
                "enabled" => AutoSDKShared460dfd8e68d49a58Status.Enabled,
                "errored" => AutoSDKShared460dfd8e68d49a58Status.Errored,
                _ => null,
            };
        }
    }
}