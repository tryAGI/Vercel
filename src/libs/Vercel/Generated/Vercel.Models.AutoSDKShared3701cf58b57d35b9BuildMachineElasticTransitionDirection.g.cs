
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared3701cf58b57d35b9BuildMachineElasticTransitionDirection
    {
        /// <summary>
        ///
        /// </summary>
        Downgrade,
        /// <summary>
        ///
        /// </summary>
        Upgrade,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKShared3701cf58b57d35b9BuildMachineElasticTransitionDirectionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared3701cf58b57d35b9BuildMachineElasticTransitionDirection value)
        {
            return value switch
            {
                AutoSDKShared3701cf58b57d35b9BuildMachineElasticTransitionDirection.Downgrade => "downgrade",
                AutoSDKShared3701cf58b57d35b9BuildMachineElasticTransitionDirection.Upgrade => "upgrade",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared3701cf58b57d35b9BuildMachineElasticTransitionDirection? ToEnum(string value)
        {
            return value switch
            {
                "downgrade" => AutoSDKShared3701cf58b57d35b9BuildMachineElasticTransitionDirection.Downgrade,
                "upgrade" => AutoSDKShared3701cf58b57d35b9BuildMachineElasticTransitionDirection.Upgrade,
                _ => null,
            };
        }
    }
}