
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared3701cf58b57d35b9ElasticBuildMachineVariant3Label
    {
        /// <summary>
        ///
        /// </summary>
        x14cpu28gb,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKShared3701cf58b57d35b9ElasticBuildMachineVariant3LabelExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared3701cf58b57d35b9ElasticBuildMachineVariant3Label value)
        {
            return value switch
            {
                AutoSDKShared3701cf58b57d35b9ElasticBuildMachineVariant3Label.x14cpu28gb => "14cpu-28gb",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared3701cf58b57d35b9ElasticBuildMachineVariant3Label? ToEnum(string value)
        {
            return value switch
            {
                "14cpu-28gb" => AutoSDKShared3701cf58b57d35b9ElasticBuildMachineVariant3Label.x14cpu28gb,
                _ => null,
            };
        }
    }
}