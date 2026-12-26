
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared81b28f40f77f376cConditionConditionGroupItemConditionOp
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
    public static class AutoSDKShared81b28f40f77f376cConditionConditionGroupItemConditionOpExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared81b28f40f77f376cConditionConditionGroupItemConditionOp value)
        {
            return value switch
            {
                AutoSDKShared81b28f40f77f376cConditionConditionGroupItemConditionOp.Eq => "eq",
                AutoSDKShared81b28f40f77f376cConditionConditionGroupItemConditionOp.Ex => "ex",
                AutoSDKShared81b28f40f77f376cConditionConditionGroupItemConditionOp.Gt => "gt",
                AutoSDKShared81b28f40f77f376cConditionConditionGroupItemConditionOp.Gte => "gte",
                AutoSDKShared81b28f40f77f376cConditionConditionGroupItemConditionOp.Inc => "inc",
                AutoSDKShared81b28f40f77f376cConditionConditionGroupItemConditionOp.List => "list",
                AutoSDKShared81b28f40f77f376cConditionConditionGroupItemConditionOp.Lt => "lt",
                AutoSDKShared81b28f40f77f376cConditionConditionGroupItemConditionOp.Lte => "lte",
                AutoSDKShared81b28f40f77f376cConditionConditionGroupItemConditionOp.Neq => "neq",
                AutoSDKShared81b28f40f77f376cConditionConditionGroupItemConditionOp.Nex => "nex",
                AutoSDKShared81b28f40f77f376cConditionConditionGroupItemConditionOp.Ninc => "ninc",
                AutoSDKShared81b28f40f77f376cConditionConditionGroupItemConditionOp.Pre => "pre",
                AutoSDKShared81b28f40f77f376cConditionConditionGroupItemConditionOp.Re => "re",
                AutoSDKShared81b28f40f77f376cConditionConditionGroupItemConditionOp.Sub => "sub",
                AutoSDKShared81b28f40f77f376cConditionConditionGroupItemConditionOp.Suf => "suf",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared81b28f40f77f376cConditionConditionGroupItemConditionOp? ToEnum(string value)
        {
            return value switch
            {
                "eq" => AutoSDKShared81b28f40f77f376cConditionConditionGroupItemConditionOp.Eq,
                "ex" => AutoSDKShared81b28f40f77f376cConditionConditionGroupItemConditionOp.Ex,
                "gt" => AutoSDKShared81b28f40f77f376cConditionConditionGroupItemConditionOp.Gt,
                "gte" => AutoSDKShared81b28f40f77f376cConditionConditionGroupItemConditionOp.Gte,
                "inc" => AutoSDKShared81b28f40f77f376cConditionConditionGroupItemConditionOp.Inc,
                "list" => AutoSDKShared81b28f40f77f376cConditionConditionGroupItemConditionOp.List,
                "lt" => AutoSDKShared81b28f40f77f376cConditionConditionGroupItemConditionOp.Lt,
                "lte" => AutoSDKShared81b28f40f77f376cConditionConditionGroupItemConditionOp.Lte,
                "neq" => AutoSDKShared81b28f40f77f376cConditionConditionGroupItemConditionOp.Neq,
                "nex" => AutoSDKShared81b28f40f77f376cConditionConditionGroupItemConditionOp.Nex,
                "ninc" => AutoSDKShared81b28f40f77f376cConditionConditionGroupItemConditionOp.Ninc,
                "pre" => AutoSDKShared81b28f40f77f376cConditionConditionGroupItemConditionOp.Pre,
                "re" => AutoSDKShared81b28f40f77f376cConditionConditionGroupItemConditionOp.Re,
                "sub" => AutoSDKShared81b28f40f77f376cConditionConditionGroupItemConditionOp.Sub,
                "suf" => AutoSDKShared81b28f40f77f376cConditionConditionGroupItemConditionOp.Suf,
                _ => null,
            };
        }
    }
}