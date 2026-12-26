
#nullable enable

namespace Vercel
{
    /// <summary>
    /// The CPU architecture of the sandbox. When omitted, the sandbox uses the architecture of its snapshot or image. An image built for both architectures defaults to `amd64`. `arm64` is in beta.<br/>
    /// Example: arm64
    /// </summary>
    public enum CreateSandboxesV3RequestArchitecture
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
    public static class CreateSandboxesV3RequestArchitectureExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateSandboxesV3RequestArchitecture value)
        {
            return value switch
            {
                CreateSandboxesV3RequestArchitecture.Amd64 => "amd64",
                CreateSandboxesV3RequestArchitecture.Arm64 => "arm64",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateSandboxesV3RequestArchitecture? ToEnum(string value)
        {
            return value switch
            {
                "amd64" => CreateSandboxesV3RequestArchitecture.Amd64,
                "arm64" => CreateSandboxesV3RequestArchitecture.Arm64,
                _ => null,
            };
        }
    }
}