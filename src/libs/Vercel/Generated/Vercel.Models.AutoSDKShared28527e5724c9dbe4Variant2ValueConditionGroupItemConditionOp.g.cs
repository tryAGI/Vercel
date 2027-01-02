
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared28527e5724c9dbe4Variant2ValueConditionGroupItemConditionOp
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
    public static class AutoSDKShared28527e5724c9dbe4Variant2ValueConditionGroupItemConditionOpExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared28527e5724c9dbe4Variant2ValueConditionGroupItemConditionOp value)
        {
            return value switch
            {
                AutoSDKShared28527e5724c9dbe4Variant2ValueConditionGroupItemConditionOp.Eq => "eq",
                AutoSDKShared28527e5724c9dbe4Variant2ValueConditionGroupItemConditionOp.Ex => "ex",
                AutoSDKShared28527e5724c9dbe4Variant2ValueConditionGroupItemConditionOp.Gt => "gt",
                AutoSDKShared28527e5724c9dbe4Variant2ValueConditionGroupItemConditionOp.Gte => "gte",
                AutoSDKShared28527e5724c9dbe4Variant2ValueConditionGroupItemConditionOp.Inc => "inc",
                AutoSDKShared28527e5724c9dbe4Variant2ValueConditionGroupItemConditionOp.List => "list",
                AutoSDKShared28527e5724c9dbe4Variant2ValueConditionGroupItemConditionOp.Lt => "lt",
                AutoSDKShared28527e5724c9dbe4Variant2ValueConditionGroupItemConditionOp.Lte => "lte",
                AutoSDKShared28527e5724c9dbe4Variant2ValueConditionGroupItemConditionOp.Neq => "neq",
                AutoSDKShared28527e5724c9dbe4Variant2ValueConditionGroupItemConditionOp.Nex => "nex",
                AutoSDKShared28527e5724c9dbe4Variant2ValueConditionGroupItemConditionOp.Ninc => "ninc",
                AutoSDKShared28527e5724c9dbe4Variant2ValueConditionGroupItemConditionOp.Pre => "pre",
                AutoSDKShared28527e5724c9dbe4Variant2ValueConditionGroupItemConditionOp.Re => "re",
                AutoSDKShared28527e5724c9dbe4Variant2ValueConditionGroupItemConditionOp.Sub => "sub",
                AutoSDKShared28527e5724c9dbe4Variant2ValueConditionGroupItemConditionOp.Suf => "suf",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared28527e5724c9dbe4Variant2ValueConditionGroupItemConditionOp? ToEnum(string value)
        {
            return value switch
            {
                "eq" => AutoSDKShared28527e5724c9dbe4Variant2ValueConditionGroupItemConditionOp.Eq,
                "ex" => AutoSDKShared28527e5724c9dbe4Variant2ValueConditionGroupItemConditionOp.Ex,
                "gt" => AutoSDKShared28527e5724c9dbe4Variant2ValueConditionGroupItemConditionOp.Gt,
                "gte" => AutoSDKShared28527e5724c9dbe4Variant2ValueConditionGroupItemConditionOp.Gte,
                "inc" => AutoSDKShared28527e5724c9dbe4Variant2ValueConditionGroupItemConditionOp.Inc,
                "list" => AutoSDKShared28527e5724c9dbe4Variant2ValueConditionGroupItemConditionOp.List,
                "lt" => AutoSDKShared28527e5724c9dbe4Variant2ValueConditionGroupItemConditionOp.Lt,
                "lte" => AutoSDKShared28527e5724c9dbe4Variant2ValueConditionGroupItemConditionOp.Lte,
                "neq" => AutoSDKShared28527e5724c9dbe4Variant2ValueConditionGroupItemConditionOp.Neq,
                "nex" => AutoSDKShared28527e5724c9dbe4Variant2ValueConditionGroupItemConditionOp.Nex,
                "ninc" => AutoSDKShared28527e5724c9dbe4Variant2ValueConditionGroupItemConditionOp.Ninc,
                "pre" => AutoSDKShared28527e5724c9dbe4Variant2ValueConditionGroupItemConditionOp.Pre,
                "re" => AutoSDKShared28527e5724c9dbe4Variant2ValueConditionGroupItemConditionOp.Re,
                "sub" => AutoSDKShared28527e5724c9dbe4Variant2ValueConditionGroupItemConditionOp.Sub,
                "suf" => AutoSDKShared28527e5724c9dbe4Variant2ValueConditionGroupItemConditionOp.Suf,
                _ => null,
            };
        }
    }
}