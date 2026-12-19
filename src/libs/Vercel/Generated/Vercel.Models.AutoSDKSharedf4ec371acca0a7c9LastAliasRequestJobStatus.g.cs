
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKSharedf4ec371acca0a7c9LastAliasRequestJobStatus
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
    public static class AutoSDKSharedf4ec371acca0a7c9LastAliasRequestJobStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedf4ec371acca0a7c9LastAliasRequestJobStatus value)
        {
            return value switch
            {
                AutoSDKSharedf4ec371acca0a7c9LastAliasRequestJobStatus.Failed => "failed",
                AutoSDKSharedf4ec371acca0a7c9LastAliasRequestJobStatus.InProgress => "in-progress",
                AutoSDKSharedf4ec371acca0a7c9LastAliasRequestJobStatus.Pending => "pending",
                AutoSDKSharedf4ec371acca0a7c9LastAliasRequestJobStatus.Skipped => "skipped",
                AutoSDKSharedf4ec371acca0a7c9LastAliasRequestJobStatus.Succeeded => "succeeded",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedf4ec371acca0a7c9LastAliasRequestJobStatus? ToEnum(string value)
        {
            return value switch
            {
                "failed" => AutoSDKSharedf4ec371acca0a7c9LastAliasRequestJobStatus.Failed,
                "in-progress" => AutoSDKSharedf4ec371acca0a7c9LastAliasRequestJobStatus.InProgress,
                "pending" => AutoSDKSharedf4ec371acca0a7c9LastAliasRequestJobStatus.Pending,
                "skipped" => AutoSDKSharedf4ec371acca0a7c9LastAliasRequestJobStatus.Skipped,
                "succeeded" => AutoSDKSharedf4ec371acca0a7c9LastAliasRequestJobStatus.Succeeded,
                _ => null,
            };
        }
    }
}