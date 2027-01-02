
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared46d8fc1952afeeadElasticBuildMachineVariant2Label
    {
        /// <summary>
        ///
        /// </summary>
        Enhanced,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKShared46d8fc1952afeeadElasticBuildMachineVariant2LabelExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared46d8fc1952afeeadElasticBuildMachineVariant2Label value)
        {
            return value switch
            {
                AutoSDKShared46d8fc1952afeeadElasticBuildMachineVariant2Label.Enhanced => "enhanced",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared46d8fc1952afeeadElasticBuildMachineVariant2Label? ToEnum(string value)
        {
            return value switch
            {
                "enhanced" => AutoSDKShared46d8fc1952afeeadElasticBuildMachineVariant2Label.Enhanced,
                _ => null,
            };
        }
    }
}