
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared1259979f4c2f3d9bMaxDuration
    {
        /// <summary>
        ///
        /// </summary>
        Max,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKShared1259979f4c2f3d9bMaxDurationExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared1259979f4c2f3d9bMaxDuration value)
        {
            return value switch
            {
                AutoSDKShared1259979f4c2f3d9bMaxDuration.Max => "max",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared1259979f4c2f3d9bMaxDuration? ToEnum(string value)
        {
            return value switch
            {
                "max" => AutoSDKShared1259979f4c2f3d9bMaxDuration.Max,
                _ => null,
            };
        }
    }
}