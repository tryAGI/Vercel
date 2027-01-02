
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum GetPageIntegrityConfigResponseScriptApprovalRulesRuleScope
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
    public static class GetPageIntegrityConfigResponseScriptApprovalRulesRuleScopeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetPageIntegrityConfigResponseScriptApprovalRulesRuleScope value)
        {
            return value switch
            {
                GetPageIntegrityConfigResponseScriptApprovalRulesRuleScope.All => "all",
                GetPageIntegrityConfigResponseScriptApprovalRulesRuleScope.Preview => "preview",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetPageIntegrityConfigResponseScriptApprovalRulesRuleScope? ToEnum(string value)
        {
            return value switch
            {
                "all" => GetPageIntegrityConfigResponseScriptApprovalRulesRuleScope.All,
                "preview" => GetPageIntegrityConfigResponseScriptApprovalRulesRuleScope.Preview,
                _ => null,
            };
        }
    }
}