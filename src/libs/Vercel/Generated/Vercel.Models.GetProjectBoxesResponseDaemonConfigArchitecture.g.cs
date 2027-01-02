
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Target CPU architecture. Defaults to amd64.
    /// </summary>
    public enum GetProjectBoxesResponseDaemonConfigArchitecture
    {
        /// <summary>
        ///
        /// </summary>
        Amd64,
        /// <summary>
        ///
        /// </summary>
        Arm64,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GetProjectBoxesResponseDaemonConfigArchitectureExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetProjectBoxesResponseDaemonConfigArchitecture value)
        {
            return value switch
            {
                GetProjectBoxesResponseDaemonConfigArchitecture.Amd64 => "amd64",
                GetProjectBoxesResponseDaemonConfigArchitecture.Arm64 => "arm64",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetProjectBoxesResponseDaemonConfigArchitecture? ToEnum(string value)
        {
            return value switch
            {
                "amd64" => GetProjectBoxesResponseDaemonConfigArchitecture.Amd64,
                "arm64" => GetProjectBoxesResponseDaemonConfigArchitecture.Arm64,
                _ => null,
            };
        }
    }
}