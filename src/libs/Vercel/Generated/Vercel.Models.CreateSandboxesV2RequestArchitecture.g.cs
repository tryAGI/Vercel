
#nullable enable

namespace Vercel
{
    /// <summary>
    /// The CPU architecture of the sandbox. When omitted, the sandbox uses the architecture of its snapshot or image. An image built for both architectures defaults to `amd64`. `arm64` is in beta.<br/>
    /// Example: arm64
    /// </summary>
    public enum CreateSandboxesV2RequestArchitecture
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
    public static class CreateSandboxesV2RequestArchitectureExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateSandboxesV2RequestArchitecture value)
        {
            return value switch
            {
                CreateSandboxesV2RequestArchitecture.Amd64 => "amd64",
                CreateSandboxesV2RequestArchitecture.Arm64 => "arm64",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateSandboxesV2RequestArchitecture? ToEnum(string value)
        {
            return value switch
            {
                "amd64" => CreateSandboxesV2RequestArchitecture.Amd64,
                "arm64" => CreateSandboxesV2RequestArchitecture.Arm64,
                _ => null,
            };
        }
    }
}