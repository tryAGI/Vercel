
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Action taken. Reuses the `'approved' | 'rejected'` subset of `ResourceStatus` so consumers can compare entries against the resource's current status without a separate enum.
    /// </summary>
    public enum AutoSDKSharedc80f037b81a12586DecisionHistoryItemStatus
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
    public static class AutoSDKSharedc80f037b81a12586DecisionHistoryItemStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedc80f037b81a12586DecisionHistoryItemStatus value)
        {
            return value switch
            {
                AutoSDKSharedc80f037b81a12586DecisionHistoryItemStatus.Approved => "approved",
                AutoSDKSharedc80f037b81a12586DecisionHistoryItemStatus.Rejected => "rejected",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedc80f037b81a12586DecisionHistoryItemStatus? ToEnum(string value)
        {
            return value switch
            {
                "approved" => AutoSDKSharedc80f037b81a12586DecisionHistoryItemStatus.Approved,
                "rejected" => AutoSDKSharedc80f037b81a12586DecisionHistoryItemStatus.Rejected,
                _ => null,
            };
        }
    }
}