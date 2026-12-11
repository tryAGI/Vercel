
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared93d8c65bf1270716Architecture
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
    public static class AutoSDKShared93d8c65bf1270716ArchitectureExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared93d8c65bf1270716Architecture value)
        {
            return value switch
            {
                AutoSDKShared93d8c65bf1270716Architecture.Arm64 => "arm64",
                AutoSDKShared93d8c65bf1270716Architecture.X8664 => "x86_64",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared93d8c65bf1270716Architecture? ToEnum(string value)
        {
            return value switch
            {
                "arm64" => AutoSDKShared93d8c65bf1270716Architecture.Arm64,
                "x86_64" => AutoSDKShared93d8c65bf1270716Architecture.X8664,
                _ => null,
            };
        }
    }
}