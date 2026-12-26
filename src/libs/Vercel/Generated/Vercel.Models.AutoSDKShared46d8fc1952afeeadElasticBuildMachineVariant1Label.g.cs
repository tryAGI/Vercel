
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared46d8fc1952afeeadElasticBuildMachineVariant1Label
    {
        /// <summary>
        ///
        /// </summary>
        Standard,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKShared46d8fc1952afeeadElasticBuildMachineVariant1LabelExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared46d8fc1952afeeadElasticBuildMachineVariant1Label value)
        {
            return value switch
            {
                AutoSDKShared46d8fc1952afeeadElasticBuildMachineVariant1Label.Standard => "standard",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared46d8fc1952afeeadElasticBuildMachineVariant1Label? ToEnum(string value)
        {
            return value switch
            {
                "standard" => AutoSDKShared46d8fc1952afeeadElasticBuildMachineVariant1Label.Standard,
                _ => null,
            };
        }
    }
}