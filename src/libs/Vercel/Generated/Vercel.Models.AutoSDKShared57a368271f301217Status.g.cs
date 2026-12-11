
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared57a368271f301217Status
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
    public static class AutoSDKShared57a368271f301217StatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared57a368271f301217Status value)
        {
            return value switch
            {
                AutoSDKShared57a368271f301217Status.Disabled => "disabled",
                AutoSDKShared57a368271f301217Status.Enabled => "enabled",
                AutoSDKShared57a368271f301217Status.Errored => "errored",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared57a368271f301217Status? ToEnum(string value)
        {
            return value switch
            {
                "disabled" => AutoSDKShared57a368271f301217Status.Disabled,
                "enabled" => AutoSDKShared57a368271f301217Status.Enabled,
                "errored" => AutoSDKShared57a368271f301217Status.Errored,
                _ => null,
            };
        }
    }
}