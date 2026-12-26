
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Recorded on every deployment created since December 2026, from the project's `resourceConfig.buildMachine.architecture`. Absent on older deployments, which means x86_64.
    /// </summary>
    public enum AutoSDKShared5f5e5435cf9a15a0Variant1Architecture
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
    public static class AutoSDKShared5f5e5435cf9a15a0Variant1ArchitectureExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared5f5e5435cf9a15a0Variant1Architecture value)
        {
            return value switch
            {
                AutoSDKShared5f5e5435cf9a15a0Variant1Architecture.Arm64 => "arm64",
                AutoSDKShared5f5e5435cf9a15a0Variant1Architecture.X8664 => "x86_64",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared5f5e5435cf9a15a0Variant1Architecture? ToEnum(string value)
        {
            return value switch
            {
                "arm64" => AutoSDKShared5f5e5435cf9a15a0Variant1Architecture.Arm64,
                "x86_64" => AutoSDKShared5f5e5435cf9a15a0Variant1Architecture.X8664,
                _ => null,
            };
        }
    }
}