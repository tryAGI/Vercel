
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared46d8fc1952afeeadBuildMachineArchitecture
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
    public static class AutoSDKShared46d8fc1952afeeadBuildMachineArchitectureExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared46d8fc1952afeeadBuildMachineArchitecture value)
        {
            return value switch
            {
                AutoSDKShared46d8fc1952afeeadBuildMachineArchitecture.Arm64 => "arm64",
                AutoSDKShared46d8fc1952afeeadBuildMachineArchitecture.X8664 => "x86_64",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared46d8fc1952afeeadBuildMachineArchitecture? ToEnum(string value)
        {
            return value switch
            {
                "arm64" => AutoSDKShared46d8fc1952afeeadBuildMachineArchitecture.Arm64,
                "x86_64" => AutoSDKShared46d8fc1952afeeadBuildMachineArchitecture.X8664,
                _ => null,
            };
        }
    }
}