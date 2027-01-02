
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared46d8fc1952afeeadElasticBuildMachineVariant3Label
    {
        /// <summary>
        ///
        /// </summary>
        x14cpu28gb,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKShared46d8fc1952afeeadElasticBuildMachineVariant3LabelExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared46d8fc1952afeeadElasticBuildMachineVariant3Label value)
        {
            return value switch
            {
                AutoSDKShared46d8fc1952afeeadElasticBuildMachineVariant3Label.x14cpu28gb => "14cpu-28gb",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared46d8fc1952afeeadElasticBuildMachineVariant3Label? ToEnum(string value)
        {
            return value switch
            {
                "14cpu-28gb" => AutoSDKShared46d8fc1952afeeadElasticBuildMachineVariant3Label.x14cpu28gb,
                _ => null,
            };
        }
    }
}