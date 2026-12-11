
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared3701cf58b57d35b9ElasticBuildMachineVariant4Label
    {
        /// <summary>
        ///
        /// </summary>
        Turbo,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKShared3701cf58b57d35b9ElasticBuildMachineVariant4LabelExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared3701cf58b57d35b9ElasticBuildMachineVariant4Label value)
        {
            return value switch
            {
                AutoSDKShared3701cf58b57d35b9ElasticBuildMachineVariant4Label.Turbo => "turbo",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared3701cf58b57d35b9ElasticBuildMachineVariant4Label? ToEnum(string value)
        {
            return value switch
            {
                "turbo" => AutoSDKShared3701cf58b57d35b9ElasticBuildMachineVariant4Label.Turbo,
                _ => null,
            };
        }
    }
}