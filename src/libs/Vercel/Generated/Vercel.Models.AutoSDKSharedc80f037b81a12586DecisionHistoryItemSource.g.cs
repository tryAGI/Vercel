
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Optional provenance for decisions automated by a standing script rule.
    /// </summary>
    public enum AutoSDKSharedc80f037b81a12586DecisionHistoryItemSource
    {
        /// <summary>
        ///
        /// </summary>
        ScriptApprovalRule,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKSharedc80f037b81a12586DecisionHistoryItemSourceExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedc80f037b81a12586DecisionHistoryItemSource value)
        {
            return value switch
            {
                AutoSDKSharedc80f037b81a12586DecisionHistoryItemSource.ScriptApprovalRule => "script-approval-rule",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedc80f037b81a12586DecisionHistoryItemSource? ToEnum(string value)
        {
            return value switch
            {
                "script-approval-rule" => AutoSDKSharedc80f037b81a12586DecisionHistoryItemSource.ScriptApprovalRule,
                _ => null,
            };
        }
    }
}