
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum PutPageIntegrityConfigRequestScriptApprovalRulesRuleScope
    {
        /// <summary>
        ///
        /// </summary>
        All,
        /// <summary>
        ///
        /// </summary>
        Preview,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PutPageIntegrityConfigRequestScriptApprovalRulesRuleScopeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PutPageIntegrityConfigRequestScriptApprovalRulesRuleScope value)
        {
            return value switch
            {
                PutPageIntegrityConfigRequestScriptApprovalRulesRuleScope.All => "all",
                PutPageIntegrityConfigRequestScriptApprovalRulesRuleScope.Preview => "preview",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PutPageIntegrityConfigRequestScriptApprovalRulesRuleScope? ToEnum(string value)
        {
            return value switch
            {
                "all" => PutPageIntegrityConfigRequestScriptApprovalRulesRuleScope.All,
                "preview" => PutPageIntegrityConfigRequestScriptApprovalRulesRuleScope.Preview,
                _ => null,
            };
        }
    }
}