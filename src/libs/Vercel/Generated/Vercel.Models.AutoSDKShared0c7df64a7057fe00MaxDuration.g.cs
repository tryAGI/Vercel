
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared0c7df64a7057fe00MaxDuration
    {
        /// <summary>
        ///
        /// </summary>
        Max,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKShared0c7df64a7057fe00MaxDurationExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared0c7df64a7057fe00MaxDuration value)
        {
            return value switch
            {
                AutoSDKShared0c7df64a7057fe00MaxDuration.Max => "max",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared0c7df64a7057fe00MaxDuration? ToEnum(string value)
        {
            return value switch
            {
                "max" => AutoSDKShared0c7df64a7057fe00MaxDuration.Max,
                _ => null,
            };
        }
    }
}