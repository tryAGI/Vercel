
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum PutTeamFirewallConfigRequestRuleConditionGroupItemConditionOp
    {
        /// <summary>
        ///
        /// </summary>
        Eq,
        /// <summary>
        ///
        /// </summary>
        Ex,
        /// <summary>
        ///
        /// </summary>
        Gt,
        /// <summary>
        ///
        /// </summary>
        Gte,
        /// <summary>
        ///
        /// </summary>
        Inc,
        /// <summary>
        ///
        /// </summary>
        List,
        /// <summary>
        ///
        /// </summary>
        Lt,
        /// <summary>
        ///
        /// </summary>
        Lte,
        /// <summary>
        ///
        /// </summary>
        Neq,
        /// <summary>
        ///
        /// </summary>
        Nex,
        /// <summary>
        ///
        /// </summary>
        Ninc,
        /// <summary>
        ///
        /// </summary>
        Pre,
        /// <summary>
        ///
        /// </summary>
        Re,
        /// <summary>
        ///
        /// </summary>
        Sub,
        /// <summary>
        ///
        /// </summary>
        Suf,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PutTeamFirewallConfigRequestRuleConditionGroupItemConditionOpExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PutTeamFirewallConfigRequestRuleConditionGroupItemConditionOp value)
        {
            return value switch
            {
                PutTeamFirewallConfigRequestRuleConditionGroupItemConditionOp.Eq => "eq",
                PutTeamFirewallConfigRequestRuleConditionGroupItemConditionOp.Ex => "ex",
                PutTeamFirewallConfigRequestRuleConditionGroupItemConditionOp.Gt => "gt",
                PutTeamFirewallConfigRequestRuleConditionGroupItemConditionOp.Gte => "gte",
                PutTeamFirewallConfigRequestRuleConditionGroupItemConditionOp.Inc => "inc",
                PutTeamFirewallConfigRequestRuleConditionGroupItemConditionOp.List => "list",
                PutTeamFirewallConfigRequestRuleConditionGroupItemConditionOp.Lt => "lt",
                PutTeamFirewallConfigRequestRuleConditionGroupItemConditionOp.Lte => "lte",
                PutTeamFirewallConfigRequestRuleConditionGroupItemConditionOp.Neq => "neq",
                PutTeamFirewallConfigRequestRuleConditionGroupItemConditionOp.Nex => "nex",
                PutTeamFirewallConfigRequestRuleConditionGroupItemConditionOp.Ninc => "ninc",
                PutTeamFirewallConfigRequestRuleConditionGroupItemConditionOp.Pre => "pre",
                PutTeamFirewallConfigRequestRuleConditionGroupItemConditionOp.Re => "re",
                PutTeamFirewallConfigRequestRuleConditionGroupItemConditionOp.Sub => "sub",
                PutTeamFirewallConfigRequestRuleConditionGroupItemConditionOp.Suf => "suf",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PutTeamFirewallConfigRequestRuleConditionGroupItemConditionOp? ToEnum(string value)
        {
            return value switch
            {
                "eq" => PutTeamFirewallConfigRequestRuleConditionGroupItemConditionOp.Eq,
                "ex" => PutTeamFirewallConfigRequestRuleConditionGroupItemConditionOp.Ex,
                "gt" => PutTeamFirewallConfigRequestRuleConditionGroupItemConditionOp.Gt,
                "gte" => PutTeamFirewallConfigRequestRuleConditionGroupItemConditionOp.Gte,
                "inc" => PutTeamFirewallConfigRequestRuleConditionGroupItemConditionOp.Inc,
                "list" => PutTeamFirewallConfigRequestRuleConditionGroupItemConditionOp.List,
                "lt" => PutTeamFirewallConfigRequestRuleConditionGroupItemConditionOp.Lt,
                "lte" => PutTeamFirewallConfigRequestRuleConditionGroupItemConditionOp.Lte,
                "neq" => PutTeamFirewallConfigRequestRuleConditionGroupItemConditionOp.Neq,
                "nex" => PutTeamFirewallConfigRequestRuleConditionGroupItemConditionOp.Nex,
                "ninc" => PutTeamFirewallConfigRequestRuleConditionGroupItemConditionOp.Ninc,
                "pre" => PutTeamFirewallConfigRequestRuleConditionGroupItemConditionOp.Pre,
                "re" => PutTeamFirewallConfigRequestRuleConditionGroupItemConditionOp.Re,
                "sub" => PutTeamFirewallConfigRequestRuleConditionGroupItemConditionOp.Sub,
                "suf" => PutTeamFirewallConfigRequestRuleConditionGroupItemConditionOp.Suf,
                _ => null,
            };
        }
    }
}