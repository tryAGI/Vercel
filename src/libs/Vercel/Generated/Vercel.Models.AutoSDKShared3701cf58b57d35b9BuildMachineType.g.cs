
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared3701cf58b57d35b9BuildMachineType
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
    public static class AutoSDKShared3701cf58b57d35b9BuildMachineTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared3701cf58b57d35b9BuildMachineType value)
        {
            return value switch
            {
                AutoSDKShared3701cf58b57d35b9BuildMachineType.Basic => "basic",
                AutoSDKShared3701cf58b57d35b9BuildMachineType.Elastic => "elastic",
                AutoSDKShared3701cf58b57d35b9BuildMachineType.Enhanced => "enhanced",
                AutoSDKShared3701cf58b57d35b9BuildMachineType.Standard => "standard",
                AutoSDKShared3701cf58b57d35b9BuildMachineType.Turbo => "turbo",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared3701cf58b57d35b9BuildMachineType? ToEnum(string value)
        {
            return value switch
            {
                "basic" => AutoSDKShared3701cf58b57d35b9BuildMachineType.Basic,
                "elastic" => AutoSDKShared3701cf58b57d35b9BuildMachineType.Elastic,
                "enhanced" => AutoSDKShared3701cf58b57d35b9BuildMachineType.Enhanced,
                "standard" => AutoSDKShared3701cf58b57d35b9BuildMachineType.Standard,
                "turbo" => AutoSDKShared3701cf58b57d35b9BuildMachineType.Turbo,
                _ => null,
            };
        }
    }
}