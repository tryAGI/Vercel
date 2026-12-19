
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared3701cf58b57d35b9ElasticBuildMachineVariant1Label
    {
        /// <summary>
        ///
        /// </summary>
        Standard,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKShared3701cf58b57d35b9ElasticBuildMachineVariant1LabelExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared3701cf58b57d35b9ElasticBuildMachineVariant1Label value)
        {
            return value switch
            {
                AutoSDKShared3701cf58b57d35b9ElasticBuildMachineVariant1Label.Standard => "standard",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared3701cf58b57d35b9ElasticBuildMachineVariant1Label? ToEnum(string value)
        {
            return value switch
            {
                "standard" => AutoSDKShared3701cf58b57d35b9ElasticBuildMachineVariant1Label.Standard,
                _ => null,
            };
        }
    }
}