
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Action taken. Reuses the `'approved' | 'rejected'` subset of `ResourceStatus` so consumers can compare entries against the resource's current status without a separate enum.
    /// </summary>
    public enum AutoSDKShared5032f46c529c51deDecisionHistoryItemStatus
    {
        /// <summary>
        ///
        /// </summary>
        Approved,
        /// <summary>
        ///
        /// </summary>
        Rejected,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKShared5032f46c529c51deDecisionHistoryItemStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared5032f46c529c51deDecisionHistoryItemStatus value)
        {
            return value switch
            {
                AutoSDKShared5032f46c529c51deDecisionHistoryItemStatus.Approved => "approved",
                AutoSDKShared5032f46c529c51deDecisionHistoryItemStatus.Rejected => "rejected",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared5032f46c529c51deDecisionHistoryItemStatus? ToEnum(string value)
        {
            return value switch
            {
                "approved" => AutoSDKShared5032f46c529c51deDecisionHistoryItemStatus.Approved,
                "rejected" => AutoSDKShared5032f46c529c51deDecisionHistoryItemStatus.Rejected,
                _ => null,
            };
        }
    }
}