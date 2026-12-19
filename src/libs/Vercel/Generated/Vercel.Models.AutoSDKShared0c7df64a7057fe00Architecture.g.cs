
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared0c7df64a7057fe00Architecture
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
    public static class AutoSDKShared0c7df64a7057fe00ArchitectureExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared0c7df64a7057fe00Architecture value)
        {
            return value switch
            {
                AutoSDKShared0c7df64a7057fe00Architecture.Arm64 => "arm64",
                AutoSDKShared0c7df64a7057fe00Architecture.X8664 => "x86_64",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared0c7df64a7057fe00Architecture? ToEnum(string value)
        {
            return value switch
            {
                "arm64" => AutoSDKShared0c7df64a7057fe00Architecture.Arm64,
                "x86_64" => AutoSDKShared0c7df64a7057fe00Architecture.X8664,
                _ => null,
            };
        }
    }
}