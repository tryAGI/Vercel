
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKSharedc096c4bc447c535aConditionConditionGroupItemConditionOp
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
    public static class AutoSDKSharedc096c4bc447c535aConditionConditionGroupItemConditionOpExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedc096c4bc447c535aConditionConditionGroupItemConditionOp value)
        {
            return value switch
            {
                AutoSDKSharedc096c4bc447c535aConditionConditionGroupItemConditionOp.Eq => "eq",
                AutoSDKSharedc096c4bc447c535aConditionConditionGroupItemConditionOp.Ex => "ex",
                AutoSDKSharedc096c4bc447c535aConditionConditionGroupItemConditionOp.Gt => "gt",
                AutoSDKSharedc096c4bc447c535aConditionConditionGroupItemConditionOp.Gte => "gte",
                AutoSDKSharedc096c4bc447c535aConditionConditionGroupItemConditionOp.Inc => "inc",
                AutoSDKSharedc096c4bc447c535aConditionConditionGroupItemConditionOp.List => "list",
                AutoSDKSharedc096c4bc447c535aConditionConditionGroupItemConditionOp.Lt => "lt",
                AutoSDKSharedc096c4bc447c535aConditionConditionGroupItemConditionOp.Lte => "lte",
                AutoSDKSharedc096c4bc447c535aConditionConditionGroupItemConditionOp.Neq => "neq",
                AutoSDKSharedc096c4bc447c535aConditionConditionGroupItemConditionOp.Nex => "nex",
                AutoSDKSharedc096c4bc447c535aConditionConditionGroupItemConditionOp.Ninc => "ninc",
                AutoSDKSharedc096c4bc447c535aConditionConditionGroupItemConditionOp.Pre => "pre",
                AutoSDKSharedc096c4bc447c535aConditionConditionGroupItemConditionOp.Re => "re",
                AutoSDKSharedc096c4bc447c535aConditionConditionGroupItemConditionOp.Sub => "sub",
                AutoSDKSharedc096c4bc447c535aConditionConditionGroupItemConditionOp.Suf => "suf",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedc096c4bc447c535aConditionConditionGroupItemConditionOp? ToEnum(string value)
        {
            return value switch
            {
                "eq" => AutoSDKSharedc096c4bc447c535aConditionConditionGroupItemConditionOp.Eq,
                "ex" => AutoSDKSharedc096c4bc447c535aConditionConditionGroupItemConditionOp.Ex,
                "gt" => AutoSDKSharedc096c4bc447c535aConditionConditionGroupItemConditionOp.Gt,
                "gte" => AutoSDKSharedc096c4bc447c535aConditionConditionGroupItemConditionOp.Gte,
                "inc" => AutoSDKSharedc096c4bc447c535aConditionConditionGroupItemConditionOp.Inc,
                "list" => AutoSDKSharedc096c4bc447c535aConditionConditionGroupItemConditionOp.List,
                "lt" => AutoSDKSharedc096c4bc447c535aConditionConditionGroupItemConditionOp.Lt,
                "lte" => AutoSDKSharedc096c4bc447c535aConditionConditionGroupItemConditionOp.Lte,
                "neq" => AutoSDKSharedc096c4bc447c535aConditionConditionGroupItemConditionOp.Neq,
                "nex" => AutoSDKSharedc096c4bc447c535aConditionConditionGroupItemConditionOp.Nex,
                "ninc" => AutoSDKSharedc096c4bc447c535aConditionConditionGroupItemConditionOp.Ninc,
                "pre" => AutoSDKSharedc096c4bc447c535aConditionConditionGroupItemConditionOp.Pre,
                "re" => AutoSDKSharedc096c4bc447c535aConditionConditionGroupItemConditionOp.Re,
                "sub" => AutoSDKSharedc096c4bc447c535aConditionConditionGroupItemConditionOp.Sub,
                "suf" => AutoSDKSharedc096c4bc447c535aConditionConditionGroupItemConditionOp.Suf,
                _ => null,
            };
        }
    }
}