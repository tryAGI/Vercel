
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared4eeb2998202898cfReadyState
    {
        /// <summary>
        ///
        /// </summary>
        Blocked,
        /// <summary>
        ///
        /// </summary>
        Building,
        /// <summary>
        ///
        /// </summary>
        Canceled,
        /// <summary>
        ///
        /// </summary>
        Error,
        /// <summary>
        ///
        /// </summary>
        Initializing,
        /// <summary>
        ///
        /// </summary>
        Queued,
        /// <summary>
        ///
        /// </summary>
        Ready,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKShared4eeb2998202898cfReadyStateExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared4eeb2998202898cfReadyState value)
        {
            return value switch
            {
                AutoSDKShared4eeb2998202898cfReadyState.Blocked => "BLOCKED",
                AutoSDKShared4eeb2998202898cfReadyState.Building => "BUILDING",
                AutoSDKShared4eeb2998202898cfReadyState.Canceled => "CANCELED",
                AutoSDKShared4eeb2998202898cfReadyState.Error => "ERROR",
                AutoSDKShared4eeb2998202898cfReadyState.Initializing => "INITIALIZING",
                AutoSDKShared4eeb2998202898cfReadyState.Queued => "QUEUED",
                AutoSDKShared4eeb2998202898cfReadyState.Ready => "READY",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared4eeb2998202898cfReadyState? ToEnum(string value)
        {
            return value switch
            {
                "BLOCKED" => AutoSDKShared4eeb2998202898cfReadyState.Blocked,
                "BUILDING" => AutoSDKShared4eeb2998202898cfReadyState.Building,
                "CANCELED" => AutoSDKShared4eeb2998202898cfReadyState.Canceled,
                "ERROR" => AutoSDKShared4eeb2998202898cfReadyState.Error,
                "INITIALIZING" => AutoSDKShared4eeb2998202898cfReadyState.Initializing,
                "QUEUED" => AutoSDKShared4eeb2998202898cfReadyState.Queued,
                "READY" => AutoSDKShared4eeb2998202898cfReadyState.Ready,
                _ => null,
            };
        }
    }
}