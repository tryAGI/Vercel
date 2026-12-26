
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared4eeb2998202898cfReadySubstate
    {
        /// <summary>
        ///
        /// </summary>
        Promoted,
        /// <summary>
        ///
        /// </summary>
        Rolling,
        /// <summary>
        ///
        /// </summary>
        Staged,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKShared4eeb2998202898cfReadySubstateExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared4eeb2998202898cfReadySubstate value)
        {
            return value switch
            {
                AutoSDKShared4eeb2998202898cfReadySubstate.Promoted => "PROMOTED",
                AutoSDKShared4eeb2998202898cfReadySubstate.Rolling => "ROLLING",
                AutoSDKShared4eeb2998202898cfReadySubstate.Staged => "STAGED",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared4eeb2998202898cfReadySubstate? ToEnum(string value)
        {
            return value switch
            {
                "PROMOTED" => AutoSDKShared4eeb2998202898cfReadySubstate.Promoted,
                "ROLLING" => AutoSDKShared4eeb2998202898cfReadySubstate.Rolling,
                "STAGED" => AutoSDKShared4eeb2998202898cfReadySubstate.Staged,
                _ => null,
            };
        }
    }
}