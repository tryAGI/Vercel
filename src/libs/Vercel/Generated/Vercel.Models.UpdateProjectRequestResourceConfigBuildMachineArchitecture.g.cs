
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum UpdateProjectRequestResourceConfigBuildMachineArchitecture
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
    public static class UpdateProjectRequestResourceConfigBuildMachineArchitectureExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this UpdateProjectRequestResourceConfigBuildMachineArchitecture value)
        {
            return value switch
            {
                UpdateProjectRequestResourceConfigBuildMachineArchitecture.Arm64 => "arm64",
                UpdateProjectRequestResourceConfigBuildMachineArchitecture.X8664 => "x86_64",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static UpdateProjectRequestResourceConfigBuildMachineArchitecture? ToEnum(string value)
        {
            return value switch
            {
                "arm64" => UpdateProjectRequestResourceConfigBuildMachineArchitecture.Arm64,
                "x86_64" => UpdateProjectRequestResourceConfigBuildMachineArchitecture.X8664,
                _ => null,
            };
        }
    }
}