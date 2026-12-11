
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared93d8c65bf1270716MaxDuration
    {
        /// <summary>
        ///
        /// </summary>
        Max,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKShared93d8c65bf1270716MaxDurationExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared93d8c65bf1270716MaxDuration value)
        {
            return value switch
            {
                AutoSDKShared93d8c65bf1270716MaxDuration.Max => "max",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared93d8c65bf1270716MaxDuration? ToEnum(string value)
        {
            return value switch
            {
                "max" => AutoSDKShared93d8c65bf1270716MaxDuration.Max,
                _ => null,
            };
        }
    }
}