
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared99ce5db9addb5a0bStatus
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
    public static class AutoSDKShared99ce5db9addb5a0bStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared99ce5db9addb5a0bStatus value)
        {
            return value switch
            {
                AutoSDKShared99ce5db9addb5a0bStatus.Disabled => "disabled",
                AutoSDKShared99ce5db9addb5a0bStatus.Enabled => "enabled",
                AutoSDKShared99ce5db9addb5a0bStatus.Errored => "errored",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared99ce5db9addb5a0bStatus? ToEnum(string value)
        {
            return value switch
            {
                "disabled" => AutoSDKShared99ce5db9addb5a0bStatus.Disabled,
                "enabled" => AutoSDKShared99ce5db9addb5a0bStatus.Enabled,
                "errored" => AutoSDKShared99ce5db9addb5a0bStatus.Errored,
                _ => null,
            };
        }
    }
}