
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared46d8fc1952afeeadElasticBuildMachineVariant4Label
    {
        /// <summary>
        ///
        /// </summary>
        Turbo,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKShared46d8fc1952afeeadElasticBuildMachineVariant4LabelExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared46d8fc1952afeeadElasticBuildMachineVariant4Label value)
        {
            return value switch
            {
                AutoSDKShared46d8fc1952afeeadElasticBuildMachineVariant4Label.Turbo => "turbo",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared46d8fc1952afeeadElasticBuildMachineVariant4Label? ToEnum(string value)
        {
            return value switch
            {
                "turbo" => AutoSDKShared46d8fc1952afeeadElasticBuildMachineVariant4Label.Turbo,
                _ => null,
            };
        }
    }
}