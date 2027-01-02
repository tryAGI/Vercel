
#nullable enable

namespace Vercel
{
    /// <summary>
    /// CPU architecture at launch. Defaults to amd64.
    /// </summary>
    public enum GetProjectBoxesResponseDaemonInstancesItemArchitecture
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
    public static class GetProjectBoxesResponseDaemonInstancesItemArchitectureExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetProjectBoxesResponseDaemonInstancesItemArchitecture value)
        {
            return value switch
            {
                GetProjectBoxesResponseDaemonInstancesItemArchitecture.Amd64 => "amd64",
                GetProjectBoxesResponseDaemonInstancesItemArchitecture.Arm64 => "arm64",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetProjectBoxesResponseDaemonInstancesItemArchitecture? ToEnum(string value)
        {
            return value switch
            {
                "amd64" => GetProjectBoxesResponseDaemonInstancesItemArchitecture.Amd64,
                "arm64" => GetProjectBoxesResponseDaemonInstancesItemArchitecture.Arm64,
                _ => null,
            };
        }
    }
}