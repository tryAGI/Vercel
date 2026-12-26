
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared46d8fc1952afeeadBuildMachineSelection
    {
        /// <summary>
        ///
        /// </summary>
        Elastic,
        /// <summary>
        ///
        /// </summary>
        Fixed,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKShared46d8fc1952afeeadBuildMachineSelectionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared46d8fc1952afeeadBuildMachineSelection value)
        {
            return value switch
            {
                AutoSDKShared46d8fc1952afeeadBuildMachineSelection.Elastic => "elastic",
                AutoSDKShared46d8fc1952afeeadBuildMachineSelection.Fixed => "fixed",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared46d8fc1952afeeadBuildMachineSelection? ToEnum(string value)
        {
            return value switch
            {
                "elastic" => AutoSDKShared46d8fc1952afeeadBuildMachineSelection.Elastic,
                "fixed" => AutoSDKShared46d8fc1952afeeadBuildMachineSelection.Fixed,
                _ => null,
            };
        }
    }
}