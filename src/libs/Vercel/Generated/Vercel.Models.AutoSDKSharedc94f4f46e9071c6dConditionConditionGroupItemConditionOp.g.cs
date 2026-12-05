
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKSharedc94f4f46e9071c6dConditionConditionGroupItemConditionOp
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
    public static class AutoSDKSharedc94f4f46e9071c6dConditionConditionGroupItemConditionOpExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedc94f4f46e9071c6dConditionConditionGroupItemConditionOp value)
        {
            return value switch
            {
                AutoSDKSharedc94f4f46e9071c6dConditionConditionGroupItemConditionOp.Eq => "eq",
                AutoSDKSharedc94f4f46e9071c6dConditionConditionGroupItemConditionOp.Ex => "ex",
                AutoSDKSharedc94f4f46e9071c6dConditionConditionGroupItemConditionOp.Gt => "gt",
                AutoSDKSharedc94f4f46e9071c6dConditionConditionGroupItemConditionOp.Gte => "gte",
                AutoSDKSharedc94f4f46e9071c6dConditionConditionGroupItemConditionOp.Inc => "inc",
                AutoSDKSharedc94f4f46e9071c6dConditionConditionGroupItemConditionOp.List => "list",
                AutoSDKSharedc94f4f46e9071c6dConditionConditionGroupItemConditionOp.Lt => "lt",
                AutoSDKSharedc94f4f46e9071c6dConditionConditionGroupItemConditionOp.Lte => "lte",
                AutoSDKSharedc94f4f46e9071c6dConditionConditionGroupItemConditionOp.Neq => "neq",
                AutoSDKSharedc94f4f46e9071c6dConditionConditionGroupItemConditionOp.Nex => "nex",
                AutoSDKSharedc94f4f46e9071c6dConditionConditionGroupItemConditionOp.Ninc => "ninc",
                AutoSDKSharedc94f4f46e9071c6dConditionConditionGroupItemConditionOp.Pre => "pre",
                AutoSDKSharedc94f4f46e9071c6dConditionConditionGroupItemConditionOp.Re => "re",
                AutoSDKSharedc94f4f46e9071c6dConditionConditionGroupItemConditionOp.Sub => "sub",
                AutoSDKSharedc94f4f46e9071c6dConditionConditionGroupItemConditionOp.Suf => "suf",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedc94f4f46e9071c6dConditionConditionGroupItemConditionOp? ToEnum(string value)
        {
            return value switch
            {
                "eq" => AutoSDKSharedc94f4f46e9071c6dConditionConditionGroupItemConditionOp.Eq,
                "ex" => AutoSDKSharedc94f4f46e9071c6dConditionConditionGroupItemConditionOp.Ex,
                "gt" => AutoSDKSharedc94f4f46e9071c6dConditionConditionGroupItemConditionOp.Gt,
                "gte" => AutoSDKSharedc94f4f46e9071c6dConditionConditionGroupItemConditionOp.Gte,
                "inc" => AutoSDKSharedc94f4f46e9071c6dConditionConditionGroupItemConditionOp.Inc,
                "list" => AutoSDKSharedc94f4f46e9071c6dConditionConditionGroupItemConditionOp.List,
                "lt" => AutoSDKSharedc94f4f46e9071c6dConditionConditionGroupItemConditionOp.Lt,
                "lte" => AutoSDKSharedc94f4f46e9071c6dConditionConditionGroupItemConditionOp.Lte,
                "neq" => AutoSDKSharedc94f4f46e9071c6dConditionConditionGroupItemConditionOp.Neq,
                "nex" => AutoSDKSharedc94f4f46e9071c6dConditionConditionGroupItemConditionOp.Nex,
                "ninc" => AutoSDKSharedc94f4f46e9071c6dConditionConditionGroupItemConditionOp.Ninc,
                "pre" => AutoSDKSharedc94f4f46e9071c6dConditionConditionGroupItemConditionOp.Pre,
                "re" => AutoSDKSharedc94f4f46e9071c6dConditionConditionGroupItemConditionOp.Re,
                "sub" => AutoSDKSharedc94f4f46e9071c6dConditionConditionGroupItemConditionOp.Sub,
                "suf" => AutoSDKSharedc94f4f46e9071c6dConditionConditionGroupItemConditionOp.Suf,
                _ => null,
            };
        }
    }
}