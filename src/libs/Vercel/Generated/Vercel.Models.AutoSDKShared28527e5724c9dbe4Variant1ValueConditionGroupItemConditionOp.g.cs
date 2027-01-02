
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared28527e5724c9dbe4Variant1ValueConditionGroupItemConditionOp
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
    public static class AutoSDKShared28527e5724c9dbe4Variant1ValueConditionGroupItemConditionOpExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared28527e5724c9dbe4Variant1ValueConditionGroupItemConditionOp value)
        {
            return value switch
            {
                AutoSDKShared28527e5724c9dbe4Variant1ValueConditionGroupItemConditionOp.Eq => "eq",
                AutoSDKShared28527e5724c9dbe4Variant1ValueConditionGroupItemConditionOp.Ex => "ex",
                AutoSDKShared28527e5724c9dbe4Variant1ValueConditionGroupItemConditionOp.Gt => "gt",
                AutoSDKShared28527e5724c9dbe4Variant1ValueConditionGroupItemConditionOp.Gte => "gte",
                AutoSDKShared28527e5724c9dbe4Variant1ValueConditionGroupItemConditionOp.Inc => "inc",
                AutoSDKShared28527e5724c9dbe4Variant1ValueConditionGroupItemConditionOp.List => "list",
                AutoSDKShared28527e5724c9dbe4Variant1ValueConditionGroupItemConditionOp.Lt => "lt",
                AutoSDKShared28527e5724c9dbe4Variant1ValueConditionGroupItemConditionOp.Lte => "lte",
                AutoSDKShared28527e5724c9dbe4Variant1ValueConditionGroupItemConditionOp.Neq => "neq",
                AutoSDKShared28527e5724c9dbe4Variant1ValueConditionGroupItemConditionOp.Nex => "nex",
                AutoSDKShared28527e5724c9dbe4Variant1ValueConditionGroupItemConditionOp.Ninc => "ninc",
                AutoSDKShared28527e5724c9dbe4Variant1ValueConditionGroupItemConditionOp.Pre => "pre",
                AutoSDKShared28527e5724c9dbe4Variant1ValueConditionGroupItemConditionOp.Re => "re",
                AutoSDKShared28527e5724c9dbe4Variant1ValueConditionGroupItemConditionOp.Sub => "sub",
                AutoSDKShared28527e5724c9dbe4Variant1ValueConditionGroupItemConditionOp.Suf => "suf",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared28527e5724c9dbe4Variant1ValueConditionGroupItemConditionOp? ToEnum(string value)
        {
            return value switch
            {
                "eq" => AutoSDKShared28527e5724c9dbe4Variant1ValueConditionGroupItemConditionOp.Eq,
                "ex" => AutoSDKShared28527e5724c9dbe4Variant1ValueConditionGroupItemConditionOp.Ex,
                "gt" => AutoSDKShared28527e5724c9dbe4Variant1ValueConditionGroupItemConditionOp.Gt,
                "gte" => AutoSDKShared28527e5724c9dbe4Variant1ValueConditionGroupItemConditionOp.Gte,
                "inc" => AutoSDKShared28527e5724c9dbe4Variant1ValueConditionGroupItemConditionOp.Inc,
                "list" => AutoSDKShared28527e5724c9dbe4Variant1ValueConditionGroupItemConditionOp.List,
                "lt" => AutoSDKShared28527e5724c9dbe4Variant1ValueConditionGroupItemConditionOp.Lt,
                "lte" => AutoSDKShared28527e5724c9dbe4Variant1ValueConditionGroupItemConditionOp.Lte,
                "neq" => AutoSDKShared28527e5724c9dbe4Variant1ValueConditionGroupItemConditionOp.Neq,
                "nex" => AutoSDKShared28527e5724c9dbe4Variant1ValueConditionGroupItemConditionOp.Nex,
                "ninc" => AutoSDKShared28527e5724c9dbe4Variant1ValueConditionGroupItemConditionOp.Ninc,
                "pre" => AutoSDKShared28527e5724c9dbe4Variant1ValueConditionGroupItemConditionOp.Pre,
                "re" => AutoSDKShared28527e5724c9dbe4Variant1ValueConditionGroupItemConditionOp.Re,
                "sub" => AutoSDKShared28527e5724c9dbe4Variant1ValueConditionGroupItemConditionOp.Sub,
                "suf" => AutoSDKShared28527e5724c9dbe4Variant1ValueConditionGroupItemConditionOp.Suf,
                _ => null,
            };
        }
    }
}