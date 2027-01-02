
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared2586402c61a23706ConditionConditionGroupItemConditionOp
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
    public static class AutoSDKShared2586402c61a23706ConditionConditionGroupItemConditionOpExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared2586402c61a23706ConditionConditionGroupItemConditionOp value)
        {
            return value switch
            {
                AutoSDKShared2586402c61a23706ConditionConditionGroupItemConditionOp.Eq => "eq",
                AutoSDKShared2586402c61a23706ConditionConditionGroupItemConditionOp.Ex => "ex",
                AutoSDKShared2586402c61a23706ConditionConditionGroupItemConditionOp.Gt => "gt",
                AutoSDKShared2586402c61a23706ConditionConditionGroupItemConditionOp.Gte => "gte",
                AutoSDKShared2586402c61a23706ConditionConditionGroupItemConditionOp.Inc => "inc",
                AutoSDKShared2586402c61a23706ConditionConditionGroupItemConditionOp.List => "list",
                AutoSDKShared2586402c61a23706ConditionConditionGroupItemConditionOp.Lt => "lt",
                AutoSDKShared2586402c61a23706ConditionConditionGroupItemConditionOp.Lte => "lte",
                AutoSDKShared2586402c61a23706ConditionConditionGroupItemConditionOp.Neq => "neq",
                AutoSDKShared2586402c61a23706ConditionConditionGroupItemConditionOp.Nex => "nex",
                AutoSDKShared2586402c61a23706ConditionConditionGroupItemConditionOp.Ninc => "ninc",
                AutoSDKShared2586402c61a23706ConditionConditionGroupItemConditionOp.Pre => "pre",
                AutoSDKShared2586402c61a23706ConditionConditionGroupItemConditionOp.Re => "re",
                AutoSDKShared2586402c61a23706ConditionConditionGroupItemConditionOp.Sub => "sub",
                AutoSDKShared2586402c61a23706ConditionConditionGroupItemConditionOp.Suf => "suf",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared2586402c61a23706ConditionConditionGroupItemConditionOp? ToEnum(string value)
        {
            return value switch
            {
                "eq" => AutoSDKShared2586402c61a23706ConditionConditionGroupItemConditionOp.Eq,
                "ex" => AutoSDKShared2586402c61a23706ConditionConditionGroupItemConditionOp.Ex,
                "gt" => AutoSDKShared2586402c61a23706ConditionConditionGroupItemConditionOp.Gt,
                "gte" => AutoSDKShared2586402c61a23706ConditionConditionGroupItemConditionOp.Gte,
                "inc" => AutoSDKShared2586402c61a23706ConditionConditionGroupItemConditionOp.Inc,
                "list" => AutoSDKShared2586402c61a23706ConditionConditionGroupItemConditionOp.List,
                "lt" => AutoSDKShared2586402c61a23706ConditionConditionGroupItemConditionOp.Lt,
                "lte" => AutoSDKShared2586402c61a23706ConditionConditionGroupItemConditionOp.Lte,
                "neq" => AutoSDKShared2586402c61a23706ConditionConditionGroupItemConditionOp.Neq,
                "nex" => AutoSDKShared2586402c61a23706ConditionConditionGroupItemConditionOp.Nex,
                "ninc" => AutoSDKShared2586402c61a23706ConditionConditionGroupItemConditionOp.Ninc,
                "pre" => AutoSDKShared2586402c61a23706ConditionConditionGroupItemConditionOp.Pre,
                "re" => AutoSDKShared2586402c61a23706ConditionConditionGroupItemConditionOp.Re,
                "sub" => AutoSDKShared2586402c61a23706ConditionConditionGroupItemConditionOp.Sub,
                "suf" => AutoSDKShared2586402c61a23706ConditionConditionGroupItemConditionOp.Suf,
                _ => null,
            };
        }
    }
}