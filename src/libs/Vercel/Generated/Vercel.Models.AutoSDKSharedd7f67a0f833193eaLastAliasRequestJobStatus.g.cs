
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKSharedd7f67a0f833193eaLastAliasRequestJobStatus
    {
        /// <summary>
        ///
        /// </summary>
        Failed,
        /// <summary>
        ///
        /// </summary>
        InProgress,
        /// <summary>
        ///
        /// </summary>
        Pending,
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
    public static class AutoSDKSharedd7f67a0f833193eaLastAliasRequestJobStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedd7f67a0f833193eaLastAliasRequestJobStatus value)
        {
            return value switch
            {
                AutoSDKSharedd7f67a0f833193eaLastAliasRequestJobStatus.Failed => "failed",
                AutoSDKSharedd7f67a0f833193eaLastAliasRequestJobStatus.InProgress => "in-progress",
                AutoSDKSharedd7f67a0f833193eaLastAliasRequestJobStatus.Pending => "pending",
                AutoSDKSharedd7f67a0f833193eaLastAliasRequestJobStatus.Skipped => "skipped",
                AutoSDKSharedd7f67a0f833193eaLastAliasRequestJobStatus.Succeeded => "succeeded",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedd7f67a0f833193eaLastAliasRequestJobStatus? ToEnum(string value)
        {
            return value switch
            {
                "failed" => AutoSDKSharedd7f67a0f833193eaLastAliasRequestJobStatus.Failed,
                "in-progress" => AutoSDKSharedd7f67a0f833193eaLastAliasRequestJobStatus.InProgress,
                "pending" => AutoSDKSharedd7f67a0f833193eaLastAliasRequestJobStatus.Pending,
                "skipped" => AutoSDKSharedd7f67a0f833193eaLastAliasRequestJobStatus.Skipped,
                "succeeded" => AutoSDKSharedd7f67a0f833193eaLastAliasRequestJobStatus.Succeeded,
                _ => null,
            };
        }
    }
}