
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKSharedce6dcd5283e2d777LastAliasRequestJobStatus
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
    public static class AutoSDKSharedce6dcd5283e2d777LastAliasRequestJobStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedce6dcd5283e2d777LastAliasRequestJobStatus value)
        {
            return value switch
            {
                AutoSDKSharedce6dcd5283e2d777LastAliasRequestJobStatus.Failed => "failed",
                AutoSDKSharedce6dcd5283e2d777LastAliasRequestJobStatus.InProgress => "in-progress",
                AutoSDKSharedce6dcd5283e2d777LastAliasRequestJobStatus.Pending => "pending",
                AutoSDKSharedce6dcd5283e2d777LastAliasRequestJobStatus.Skipped => "skipped",
                AutoSDKSharedce6dcd5283e2d777LastAliasRequestJobStatus.Succeeded => "succeeded",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedce6dcd5283e2d777LastAliasRequestJobStatus? ToEnum(string value)
        {
            return value switch
            {
                "failed" => AutoSDKSharedce6dcd5283e2d777LastAliasRequestJobStatus.Failed,
                "in-progress" => AutoSDKSharedce6dcd5283e2d777LastAliasRequestJobStatus.InProgress,
                "pending" => AutoSDKSharedce6dcd5283e2d777LastAliasRequestJobStatus.Pending,
                "skipped" => AutoSDKSharedce6dcd5283e2d777LastAliasRequestJobStatus.Skipped,
                "succeeded" => AutoSDKSharedce6dcd5283e2d777LastAliasRequestJobStatus.Succeeded,
                _ => null,
            };
        }
    }
}