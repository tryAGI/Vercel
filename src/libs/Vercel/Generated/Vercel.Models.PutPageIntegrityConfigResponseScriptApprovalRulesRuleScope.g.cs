
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum PutPageIntegrityConfigResponseScriptApprovalRulesRuleScope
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
    public static class PutPageIntegrityConfigResponseScriptApprovalRulesRuleScopeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PutPageIntegrityConfigResponseScriptApprovalRulesRuleScope value)
        {
            return value switch
            {
                PutPageIntegrityConfigResponseScriptApprovalRulesRuleScope.All => "all",
                PutPageIntegrityConfigResponseScriptApprovalRulesRuleScope.Preview => "preview",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PutPageIntegrityConfigResponseScriptApprovalRulesRuleScope? ToEnum(string value)
        {
            return value switch
            {
                "all" => PutPageIntegrityConfigResponseScriptApprovalRulesRuleScope.All,
                "preview" => PutPageIntegrityConfigResponseScriptApprovalRulesRuleScope.Preview,
                _ => null,
            };
        }
    }
}