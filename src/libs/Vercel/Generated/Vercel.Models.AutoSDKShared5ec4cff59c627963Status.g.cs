
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared5ec4cff59c627963Status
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
    public static class AutoSDKShared5ec4cff59c627963StatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared5ec4cff59c627963Status value)
        {
            return value switch
            {
                AutoSDKShared5ec4cff59c627963Status.Disabled => "disabled",
                AutoSDKShared5ec4cff59c627963Status.Enabled => "enabled",
                AutoSDKShared5ec4cff59c627963Status.Errored => "errored",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared5ec4cff59c627963Status? ToEnum(string value)
        {
            return value switch
            {
                "disabled" => AutoSDKShared5ec4cff59c627963Status.Disabled,
                "enabled" => AutoSDKShared5ec4cff59c627963Status.Enabled,
                "errored" => AutoSDKShared5ec4cff59c627963Status.Errored,
                _ => null,
            };
        }
    }
}