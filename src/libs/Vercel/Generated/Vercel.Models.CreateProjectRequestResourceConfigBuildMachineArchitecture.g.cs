
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum CreateProjectRequestResourceConfigBuildMachineArchitecture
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
    public static class CreateProjectRequestResourceConfigBuildMachineArchitectureExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateProjectRequestResourceConfigBuildMachineArchitecture value)
        {
            return value switch
            {
                CreateProjectRequestResourceConfigBuildMachineArchitecture.Arm64 => "arm64",
                CreateProjectRequestResourceConfigBuildMachineArchitecture.X8664 => "x86_64",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateProjectRequestResourceConfigBuildMachineArchitecture? ToEnum(string value)
        {
            return value switch
            {
                "arm64" => CreateProjectRequestResourceConfigBuildMachineArchitecture.Arm64,
                "x86_64" => CreateProjectRequestResourceConfigBuildMachineArchitecture.X8664,
                _ => null,
            };
        }
    }
}