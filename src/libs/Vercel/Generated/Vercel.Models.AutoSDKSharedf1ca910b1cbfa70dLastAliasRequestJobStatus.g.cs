
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKSharedf1ca910b1cbfa70dLastAliasRequestJobStatus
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
    public static class AutoSDKSharedf1ca910b1cbfa70dLastAliasRequestJobStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedf1ca910b1cbfa70dLastAliasRequestJobStatus value)
        {
            return value switch
            {
                AutoSDKSharedf1ca910b1cbfa70dLastAliasRequestJobStatus.Failed => "failed",
                AutoSDKSharedf1ca910b1cbfa70dLastAliasRequestJobStatus.InProgress => "in-progress",
                AutoSDKSharedf1ca910b1cbfa70dLastAliasRequestJobStatus.Pending => "pending",
                AutoSDKSharedf1ca910b1cbfa70dLastAliasRequestJobStatus.Skipped => "skipped",
                AutoSDKSharedf1ca910b1cbfa70dLastAliasRequestJobStatus.Succeeded => "succeeded",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedf1ca910b1cbfa70dLastAliasRequestJobStatus? ToEnum(string value)
        {
            return value switch
            {
                "failed" => AutoSDKSharedf1ca910b1cbfa70dLastAliasRequestJobStatus.Failed,
                "in-progress" => AutoSDKSharedf1ca910b1cbfa70dLastAliasRequestJobStatus.InProgress,
                "pending" => AutoSDKSharedf1ca910b1cbfa70dLastAliasRequestJobStatus.Pending,
                "skipped" => AutoSDKSharedf1ca910b1cbfa70dLastAliasRequestJobStatus.Skipped,
                "succeeded" => AutoSDKSharedf1ca910b1cbfa70dLastAliasRequestJobStatus.Succeeded,
                _ => null,
            };
        }
    }
}