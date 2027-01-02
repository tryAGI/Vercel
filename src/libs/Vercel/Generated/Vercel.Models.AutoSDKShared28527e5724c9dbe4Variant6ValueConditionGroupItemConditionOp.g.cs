
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared28527e5724c9dbe4Variant6ValueConditionGroupItemConditionOp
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
    public static class AutoSDKShared28527e5724c9dbe4Variant6ValueConditionGroupItemConditionOpExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared28527e5724c9dbe4Variant6ValueConditionGroupItemConditionOp value)
        {
            return value switch
            {
                AutoSDKShared28527e5724c9dbe4Variant6ValueConditionGroupItemConditionOp.Eq => "eq",
                AutoSDKShared28527e5724c9dbe4Variant6ValueConditionGroupItemConditionOp.Ex => "ex",
                AutoSDKShared28527e5724c9dbe4Variant6ValueConditionGroupItemConditionOp.Gt => "gt",
                AutoSDKShared28527e5724c9dbe4Variant6ValueConditionGroupItemConditionOp.Gte => "gte",
                AutoSDKShared28527e5724c9dbe4Variant6ValueConditionGroupItemConditionOp.Inc => "inc",
                AutoSDKShared28527e5724c9dbe4Variant6ValueConditionGroupItemConditionOp.List => "list",
                AutoSDKShared28527e5724c9dbe4Variant6ValueConditionGroupItemConditionOp.Lt => "lt",
                AutoSDKShared28527e5724c9dbe4Variant6ValueConditionGroupItemConditionOp.Lte => "lte",
                AutoSDKShared28527e5724c9dbe4Variant6ValueConditionGroupItemConditionOp.Neq => "neq",
                AutoSDKShared28527e5724c9dbe4Variant6ValueConditionGroupItemConditionOp.Nex => "nex",
                AutoSDKShared28527e5724c9dbe4Variant6ValueConditionGroupItemConditionOp.Ninc => "ninc",
                AutoSDKShared28527e5724c9dbe4Variant6ValueConditionGroupItemConditionOp.Pre => "pre",
                AutoSDKShared28527e5724c9dbe4Variant6ValueConditionGroupItemConditionOp.Re => "re",
                AutoSDKShared28527e5724c9dbe4Variant6ValueConditionGroupItemConditionOp.Sub => "sub",
                AutoSDKShared28527e5724c9dbe4Variant6ValueConditionGroupItemConditionOp.Suf => "suf",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared28527e5724c9dbe4Variant6ValueConditionGroupItemConditionOp? ToEnum(string value)
        {
            return value switch
            {
                "eq" => AutoSDKShared28527e5724c9dbe4Variant6ValueConditionGroupItemConditionOp.Eq,
                "ex" => AutoSDKShared28527e5724c9dbe4Variant6ValueConditionGroupItemConditionOp.Ex,
                "gt" => AutoSDKShared28527e5724c9dbe4Variant6ValueConditionGroupItemConditionOp.Gt,
                "gte" => AutoSDKShared28527e5724c9dbe4Variant6ValueConditionGroupItemConditionOp.Gte,
                "inc" => AutoSDKShared28527e5724c9dbe4Variant6ValueConditionGroupItemConditionOp.Inc,
                "list" => AutoSDKShared28527e5724c9dbe4Variant6ValueConditionGroupItemConditionOp.List,
                "lt" => AutoSDKShared28527e5724c9dbe4Variant6ValueConditionGroupItemConditionOp.Lt,
                "lte" => AutoSDKShared28527e5724c9dbe4Variant6ValueConditionGroupItemConditionOp.Lte,
                "neq" => AutoSDKShared28527e5724c9dbe4Variant6ValueConditionGroupItemConditionOp.Neq,
                "nex" => AutoSDKShared28527e5724c9dbe4Variant6ValueConditionGroupItemConditionOp.Nex,
                "ninc" => AutoSDKShared28527e5724c9dbe4Variant6ValueConditionGroupItemConditionOp.Ninc,
                "pre" => AutoSDKShared28527e5724c9dbe4Variant6ValueConditionGroupItemConditionOp.Pre,
                "re" => AutoSDKShared28527e5724c9dbe4Variant6ValueConditionGroupItemConditionOp.Re,
                "sub" => AutoSDKShared28527e5724c9dbe4Variant6ValueConditionGroupItemConditionOp.Sub,
                "suf" => AutoSDKShared28527e5724c9dbe4Variant6ValueConditionGroupItemConditionOp.Suf,
                _ => null,
            };
        }
    }
}