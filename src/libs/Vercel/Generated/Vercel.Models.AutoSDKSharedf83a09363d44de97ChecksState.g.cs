
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKSharedf83a09363d44de97ChecksState
    {
        /// <summary>
        ///
        /// </summary>
        Completed,
        /// <summary>
        ///
        /// </summary>
        Registered,
        /// <summary>
        ///
        /// </summary>
        Running,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKSharedf83a09363d44de97ChecksStateExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedf83a09363d44de97ChecksState value)
        {
            return value switch
            {
                AutoSDKSharedf83a09363d44de97ChecksState.Completed => "completed",
                AutoSDKSharedf83a09363d44de97ChecksState.Registered => "registered",
                AutoSDKSharedf83a09363d44de97ChecksState.Running => "running",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedf83a09363d44de97ChecksState? ToEnum(string value)
        {
            return value switch
            {
                "completed" => AutoSDKSharedf83a09363d44de97ChecksState.Completed,
                "registered" => AutoSDKSharedf83a09363d44de97ChecksState.Registered,
                "running" => AutoSDKSharedf83a09363d44de97ChecksState.Running,
                _ => null,
            };
        }
    }
}