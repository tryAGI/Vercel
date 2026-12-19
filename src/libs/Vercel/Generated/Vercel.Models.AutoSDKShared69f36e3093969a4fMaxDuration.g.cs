
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared69f36e3093969a4fMaxDuration
    {
        /// <summary>
        ///
        /// </summary>
        Max,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKShared69f36e3093969a4fMaxDurationExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared69f36e3093969a4fMaxDuration value)
        {
            return value switch
            {
                AutoSDKShared69f36e3093969a4fMaxDuration.Max => "max",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared69f36e3093969a4fMaxDuration? ToEnum(string value)
        {
            return value switch
            {
                "max" => AutoSDKShared69f36e3093969a4fMaxDuration.Max,
                _ => null,
            };
        }
    }
}