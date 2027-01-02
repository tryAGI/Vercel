
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKSharedf83a09363d44de97ReadyState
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
    public static class AutoSDKSharedf83a09363d44de97ReadyStateExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedf83a09363d44de97ReadyState value)
        {
            return value switch
            {
                AutoSDKSharedf83a09363d44de97ReadyState.Blocked => "BLOCKED",
                AutoSDKSharedf83a09363d44de97ReadyState.Building => "BUILDING",
                AutoSDKSharedf83a09363d44de97ReadyState.Canceled => "CANCELED",
                AutoSDKSharedf83a09363d44de97ReadyState.Error => "ERROR",
                AutoSDKSharedf83a09363d44de97ReadyState.Initializing => "INITIALIZING",
                AutoSDKSharedf83a09363d44de97ReadyState.Queued => "QUEUED",
                AutoSDKSharedf83a09363d44de97ReadyState.Ready => "READY",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedf83a09363d44de97ReadyState? ToEnum(string value)
        {
            return value switch
            {
                "BLOCKED" => AutoSDKSharedf83a09363d44de97ReadyState.Blocked,
                "BUILDING" => AutoSDKSharedf83a09363d44de97ReadyState.Building,
                "CANCELED" => AutoSDKSharedf83a09363d44de97ReadyState.Canceled,
                "ERROR" => AutoSDKSharedf83a09363d44de97ReadyState.Error,
                "INITIALIZING" => AutoSDKSharedf83a09363d44de97ReadyState.Initializing,
                "QUEUED" => AutoSDKSharedf83a09363d44de97ReadyState.Queued,
                "READY" => AutoSDKSharedf83a09363d44de97ReadyState.Ready,
                _ => null,
            };
        }
    }
}