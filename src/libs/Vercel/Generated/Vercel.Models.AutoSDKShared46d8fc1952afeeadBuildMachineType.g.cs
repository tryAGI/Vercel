
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared46d8fc1952afeeadBuildMachineType
    {
        /// <summary>
        ///
        /// </summary>
        Basic,
        /// <summary>
        ///
        /// </summary>
        Elastic,
        /// <summary>
        ///
        /// </summary>
        Enhanced,
        /// <summary>
        ///
        /// </summary>
        Standard,
        /// <summary>
        ///
        /// </summary>
        Turbo,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKShared46d8fc1952afeeadBuildMachineTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared46d8fc1952afeeadBuildMachineType value)
        {
            return value switch
            {
                AutoSDKShared46d8fc1952afeeadBuildMachineType.Basic => "basic",
                AutoSDKShared46d8fc1952afeeadBuildMachineType.Elastic => "elastic",
                AutoSDKShared46d8fc1952afeeadBuildMachineType.Enhanced => "enhanced",
                AutoSDKShared46d8fc1952afeeadBuildMachineType.Standard => "standard",
                AutoSDKShared46d8fc1952afeeadBuildMachineType.Turbo => "turbo",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared46d8fc1952afeeadBuildMachineType? ToEnum(string value)
        {
            return value switch
            {
                "basic" => AutoSDKShared46d8fc1952afeeadBuildMachineType.Basic,
                "elastic" => AutoSDKShared46d8fc1952afeeadBuildMachineType.Elastic,
                "enhanced" => AutoSDKShared46d8fc1952afeeadBuildMachineType.Enhanced,
                "standard" => AutoSDKShared46d8fc1952afeeadBuildMachineType.Standard,
                "turbo" => AutoSDKShared46d8fc1952afeeadBuildMachineType.Turbo,
                _ => null,
            };
        }
    }
}