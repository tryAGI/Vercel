
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared1259979f4c2f3d9bAffinityMode
    {
        /// <summary>
        ///
        /// </summary>
        Strict,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKShared1259979f4c2f3d9bAffinityModeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared1259979f4c2f3d9bAffinityMode value)
        {
            return value switch
            {
                AutoSDKShared1259979f4c2f3d9bAffinityMode.Strict => "strict",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared1259979f4c2f3d9bAffinityMode? ToEnum(string value)
        {
            return value switch
            {
                "strict" => AutoSDKShared1259979f4c2f3d9bAffinityMode.Strict,
                _ => null,
            };
        }
    }
}