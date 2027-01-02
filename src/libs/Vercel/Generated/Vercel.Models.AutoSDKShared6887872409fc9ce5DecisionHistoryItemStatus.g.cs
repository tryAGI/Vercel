
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Action taken. Reuses the `'approved' | 'rejected'` subset of `ResourceStatus` so consumers can compare entries against the resource's current status without a separate enum.
    /// </summary>
    public enum AutoSDKShared6887872409fc9ce5DecisionHistoryItemStatus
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
    public static class AutoSDKShared6887872409fc9ce5DecisionHistoryItemStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared6887872409fc9ce5DecisionHistoryItemStatus value)
        {
            return value switch
            {
                AutoSDKShared6887872409fc9ce5DecisionHistoryItemStatus.Approved => "approved",
                AutoSDKShared6887872409fc9ce5DecisionHistoryItemStatus.Rejected => "rejected",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared6887872409fc9ce5DecisionHistoryItemStatus? ToEnum(string value)
        {
            return value switch
            {
                "approved" => AutoSDKShared6887872409fc9ce5DecisionHistoryItemStatus.Approved,
                "rejected" => AutoSDKShared6887872409fc9ce5DecisionHistoryItemStatus.Rejected,
                _ => null,
            };
        }
    }
}