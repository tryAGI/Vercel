
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared4eeb2998202898cfChecksConclusion
    {
        /// <summary>
        ///
        /// </summary>
        Canceled,
        /// <summary>
        ///
        /// </summary>
        Failed,
        /// <summary>
        ///
        /// </summary>
        Skipped,
        /// <summary>
        ///
        /// </summary>
        Succeeded,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKShared4eeb2998202898cfChecksConclusionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared4eeb2998202898cfChecksConclusion value)
        {
            return value switch
            {
                AutoSDKShared4eeb2998202898cfChecksConclusion.Canceled => "canceled",
                AutoSDKShared4eeb2998202898cfChecksConclusion.Failed => "failed",
                AutoSDKShared4eeb2998202898cfChecksConclusion.Skipped => "skipped",
                AutoSDKShared4eeb2998202898cfChecksConclusion.Succeeded => "succeeded",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared4eeb2998202898cfChecksConclusion? ToEnum(string value)
        {
            return value switch
            {
                "canceled" => AutoSDKShared4eeb2998202898cfChecksConclusion.Canceled,
                "failed" => AutoSDKShared4eeb2998202898cfChecksConclusion.Failed,
                "skipped" => AutoSDKShared4eeb2998202898cfChecksConclusion.Skipped,
                "succeeded" => AutoSDKShared4eeb2998202898cfChecksConclusion.Succeeded,
                _ => null,
            };
        }
    }
}