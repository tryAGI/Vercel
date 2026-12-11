
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared1259979f4c2f3d9bArchitecture
    {
        /// <summary>
        ///
        /// </summary>
        Arm64,
        /// <summary>
        ///
        /// </summary>
        X8664,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKShared1259979f4c2f3d9bArchitectureExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared1259979f4c2f3d9bArchitecture value)
        {
            return value switch
            {
                AutoSDKShared1259979f4c2f3d9bArchitecture.Arm64 => "arm64",
                AutoSDKShared1259979f4c2f3d9bArchitecture.X8664 => "x86_64",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared1259979f4c2f3d9bArchitecture? ToEnum(string value)
        {
            return value switch
            {
                "arm64" => AutoSDKShared1259979f4c2f3d9bArchitecture.Arm64,
                "x86_64" => AutoSDKShared1259979f4c2f3d9bArchitecture.X8664,
                _ => null,
            };
        }
    }
}