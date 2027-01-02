
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared69f36e3093969a4fArchitecture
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
    public static class AutoSDKShared69f36e3093969a4fArchitectureExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared69f36e3093969a4fArchitecture value)
        {
            return value switch
            {
                AutoSDKShared69f36e3093969a4fArchitecture.Arm64 => "arm64",
                AutoSDKShared69f36e3093969a4fArchitecture.X8664 => "x86_64",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared69f36e3093969a4fArchitecture? ToEnum(string value)
        {
            return value switch
            {
                "arm64" => AutoSDKShared69f36e3093969a4fArchitecture.Arm64,
                "x86_64" => AutoSDKShared69f36e3093969a4fArchitecture.X8664,
                _ => null,
            };
        }
    }
}