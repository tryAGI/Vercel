
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKSharedae1c8a887330d89dConditionGroupItemConditionOp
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
    public static class AutoSDKSharedae1c8a887330d89dConditionGroupItemConditionOpExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedae1c8a887330d89dConditionGroupItemConditionOp value)
        {
            return value switch
            {
                AutoSDKSharedae1c8a887330d89dConditionGroupItemConditionOp.Eq => "eq",
                AutoSDKSharedae1c8a887330d89dConditionGroupItemConditionOp.Ex => "ex",
                AutoSDKSharedae1c8a887330d89dConditionGroupItemConditionOp.Gt => "gt",
                AutoSDKSharedae1c8a887330d89dConditionGroupItemConditionOp.Gte => "gte",
                AutoSDKSharedae1c8a887330d89dConditionGroupItemConditionOp.Inc => "inc",
                AutoSDKSharedae1c8a887330d89dConditionGroupItemConditionOp.List => "list",
                AutoSDKSharedae1c8a887330d89dConditionGroupItemConditionOp.Lt => "lt",
                AutoSDKSharedae1c8a887330d89dConditionGroupItemConditionOp.Lte => "lte",
                AutoSDKSharedae1c8a887330d89dConditionGroupItemConditionOp.Neq => "neq",
                AutoSDKSharedae1c8a887330d89dConditionGroupItemConditionOp.Nex => "nex",
                AutoSDKSharedae1c8a887330d89dConditionGroupItemConditionOp.Ninc => "ninc",
                AutoSDKSharedae1c8a887330d89dConditionGroupItemConditionOp.Pre => "pre",
                AutoSDKSharedae1c8a887330d89dConditionGroupItemConditionOp.Re => "re",
                AutoSDKSharedae1c8a887330d89dConditionGroupItemConditionOp.Sub => "sub",
                AutoSDKSharedae1c8a887330d89dConditionGroupItemConditionOp.Suf => "suf",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedae1c8a887330d89dConditionGroupItemConditionOp? ToEnum(string value)
        {
            return value switch
            {
                "eq" => AutoSDKSharedae1c8a887330d89dConditionGroupItemConditionOp.Eq,
                "ex" => AutoSDKSharedae1c8a887330d89dConditionGroupItemConditionOp.Ex,
                "gt" => AutoSDKSharedae1c8a887330d89dConditionGroupItemConditionOp.Gt,
                "gte" => AutoSDKSharedae1c8a887330d89dConditionGroupItemConditionOp.Gte,
                "inc" => AutoSDKSharedae1c8a887330d89dConditionGroupItemConditionOp.Inc,
                "list" => AutoSDKSharedae1c8a887330d89dConditionGroupItemConditionOp.List,
                "lt" => AutoSDKSharedae1c8a887330d89dConditionGroupItemConditionOp.Lt,
                "lte" => AutoSDKSharedae1c8a887330d89dConditionGroupItemConditionOp.Lte,
                "neq" => AutoSDKSharedae1c8a887330d89dConditionGroupItemConditionOp.Neq,
                "nex" => AutoSDKSharedae1c8a887330d89dConditionGroupItemConditionOp.Nex,
                "ninc" => AutoSDKSharedae1c8a887330d89dConditionGroupItemConditionOp.Ninc,
                "pre" => AutoSDKSharedae1c8a887330d89dConditionGroupItemConditionOp.Pre,
                "re" => AutoSDKSharedae1c8a887330d89dConditionGroupItemConditionOp.Re,
                "sub" => AutoSDKSharedae1c8a887330d89dConditionGroupItemConditionOp.Sub,
                "suf" => AutoSDKSharedae1c8a887330d89dConditionGroupItemConditionOp.Suf,
                _ => null,
            };
        }
    }
}