
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum PutTeamFirewallConfigRequestRulesetConditionGroupItemConditionOp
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
    public static class PutTeamFirewallConfigRequestRulesetConditionGroupItemConditionOpExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PutTeamFirewallConfigRequestRulesetConditionGroupItemConditionOp value)
        {
            return value switch
            {
                PutTeamFirewallConfigRequestRulesetConditionGroupItemConditionOp.Eq => "eq",
                PutTeamFirewallConfigRequestRulesetConditionGroupItemConditionOp.Ex => "ex",
                PutTeamFirewallConfigRequestRulesetConditionGroupItemConditionOp.Gt => "gt",
                PutTeamFirewallConfigRequestRulesetConditionGroupItemConditionOp.Gte => "gte",
                PutTeamFirewallConfigRequestRulesetConditionGroupItemConditionOp.Inc => "inc",
                PutTeamFirewallConfigRequestRulesetConditionGroupItemConditionOp.List => "list",
                PutTeamFirewallConfigRequestRulesetConditionGroupItemConditionOp.Lt => "lt",
                PutTeamFirewallConfigRequestRulesetConditionGroupItemConditionOp.Lte => "lte",
                PutTeamFirewallConfigRequestRulesetConditionGroupItemConditionOp.Neq => "neq",
                PutTeamFirewallConfigRequestRulesetConditionGroupItemConditionOp.Nex => "nex",
                PutTeamFirewallConfigRequestRulesetConditionGroupItemConditionOp.Ninc => "ninc",
                PutTeamFirewallConfigRequestRulesetConditionGroupItemConditionOp.Pre => "pre",
                PutTeamFirewallConfigRequestRulesetConditionGroupItemConditionOp.Re => "re",
                PutTeamFirewallConfigRequestRulesetConditionGroupItemConditionOp.Sub => "sub",
                PutTeamFirewallConfigRequestRulesetConditionGroupItemConditionOp.Suf => "suf",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PutTeamFirewallConfigRequestRulesetConditionGroupItemConditionOp? ToEnum(string value)
        {
            return value switch
            {
                "eq" => PutTeamFirewallConfigRequestRulesetConditionGroupItemConditionOp.Eq,
                "ex" => PutTeamFirewallConfigRequestRulesetConditionGroupItemConditionOp.Ex,
                "gt" => PutTeamFirewallConfigRequestRulesetConditionGroupItemConditionOp.Gt,
                "gte" => PutTeamFirewallConfigRequestRulesetConditionGroupItemConditionOp.Gte,
                "inc" => PutTeamFirewallConfigRequestRulesetConditionGroupItemConditionOp.Inc,
                "list" => PutTeamFirewallConfigRequestRulesetConditionGroupItemConditionOp.List,
                "lt" => PutTeamFirewallConfigRequestRulesetConditionGroupItemConditionOp.Lt,
                "lte" => PutTeamFirewallConfigRequestRulesetConditionGroupItemConditionOp.Lte,
                "neq" => PutTeamFirewallConfigRequestRulesetConditionGroupItemConditionOp.Neq,
                "nex" => PutTeamFirewallConfigRequestRulesetConditionGroupItemConditionOp.Nex,
                "ninc" => PutTeamFirewallConfigRequestRulesetConditionGroupItemConditionOp.Ninc,
                "pre" => PutTeamFirewallConfigRequestRulesetConditionGroupItemConditionOp.Pre,
                "re" => PutTeamFirewallConfigRequestRulesetConditionGroupItemConditionOp.Re,
                "sub" => PutTeamFirewallConfigRequestRulesetConditionGroupItemConditionOp.Sub,
                "suf" => PutTeamFirewallConfigRequestRulesetConditionGroupItemConditionOp.Suf,
                _ => null,
            };
        }
    }
}