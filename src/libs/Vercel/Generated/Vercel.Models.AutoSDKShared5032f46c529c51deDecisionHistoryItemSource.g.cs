
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Optional provenance for decisions automated by a standing script rule.
    /// </summary>
    public enum AutoSDKShared5032f46c529c51deDecisionHistoryItemSource
    {
        /// <summary>
        ///
        /// </summary>
        ScriptApprovalRule,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKShared5032f46c529c51deDecisionHistoryItemSourceExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared5032f46c529c51deDecisionHistoryItemSource value)
        {
            return value switch
            {
                AutoSDKShared5032f46c529c51deDecisionHistoryItemSource.ScriptApprovalRule => "script-approval-rule",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared5032f46c529c51deDecisionHistoryItemSource? ToEnum(string value)
        {
            return value switch
            {
                "script-approval-rule" => AutoSDKShared5032f46c529c51deDecisionHistoryItemSource.ScriptApprovalRule,
                _ => null,
            };
        }
    }
}