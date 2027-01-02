
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKSharedf83a09363d44de97ChecksConclusion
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
    public static class AutoSDKSharedf83a09363d44de97ChecksConclusionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedf83a09363d44de97ChecksConclusion value)
        {
            return value switch
            {
                AutoSDKSharedf83a09363d44de97ChecksConclusion.Canceled => "canceled",
                AutoSDKSharedf83a09363d44de97ChecksConclusion.Failed => "failed",
                AutoSDKSharedf83a09363d44de97ChecksConclusion.Skipped => "skipped",
                AutoSDKSharedf83a09363d44de97ChecksConclusion.Succeeded => "succeeded",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedf83a09363d44de97ChecksConclusion? ToEnum(string value)
        {
            return value switch
            {
                "canceled" => AutoSDKSharedf83a09363d44de97ChecksConclusion.Canceled,
                "failed" => AutoSDKSharedf83a09363d44de97ChecksConclusion.Failed,
                "skipped" => AutoSDKSharedf83a09363d44de97ChecksConclusion.Skipped,
                "succeeded" => AutoSDKSharedf83a09363d44de97ChecksConclusion.Succeeded,
                _ => null,
            };
        }
    }
}