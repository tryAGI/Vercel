
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Optional provenance for decisions automated by a standing script rule.
    /// </summary>
    public enum AutoSDKShared6b0410b84d032651DecisionHistoryItemSource
    {
        /// <summary>
        ///
        /// </summary>
        ScriptApprovalRule,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKShared6b0410b84d032651DecisionHistoryItemSourceExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared6b0410b84d032651DecisionHistoryItemSource value)
        {
            return value switch
            {
                AutoSDKShared6b0410b84d032651DecisionHistoryItemSource.ScriptApprovalRule => "script-approval-rule",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared6b0410b84d032651DecisionHistoryItemSource? ToEnum(string value)
        {
            return value switch
            {
                "script-approval-rule" => AutoSDKShared6b0410b84d032651DecisionHistoryItemSource.ScriptApprovalRule,
                _ => null,
            };
        }
    }
}