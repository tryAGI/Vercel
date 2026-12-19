
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared62ee62be10314ce8MaxDuration
    {
        /// <summary>
        ///
        /// </summary>
        Max,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKShared62ee62be10314ce8MaxDurationExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared62ee62be10314ce8MaxDuration value)
        {
            return value switch
            {
                AutoSDKShared62ee62be10314ce8MaxDuration.Max => "max",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared62ee62be10314ce8MaxDuration? ToEnum(string value)
        {
            return value switch
            {
                "max" => AutoSDKShared62ee62be10314ce8MaxDuration.Max,
                _ => null,
            };
        }
    }
}