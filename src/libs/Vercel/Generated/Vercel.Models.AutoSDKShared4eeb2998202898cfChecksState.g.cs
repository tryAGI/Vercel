
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared4eeb2998202898cfChecksState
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
    public static class AutoSDKShared4eeb2998202898cfChecksStateExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared4eeb2998202898cfChecksState value)
        {
            return value switch
            {
                AutoSDKShared4eeb2998202898cfChecksState.Completed => "completed",
                AutoSDKShared4eeb2998202898cfChecksState.Registered => "registered",
                AutoSDKShared4eeb2998202898cfChecksState.Running => "running",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared4eeb2998202898cfChecksState? ToEnum(string value)
        {
            return value switch
            {
                "completed" => AutoSDKShared4eeb2998202898cfChecksState.Completed,
                "registered" => AutoSDKShared4eeb2998202898cfChecksState.Registered,
                "running" => AutoSDKShared4eeb2998202898cfChecksState.Running,
                _ => null,
            };
        }
    }
}