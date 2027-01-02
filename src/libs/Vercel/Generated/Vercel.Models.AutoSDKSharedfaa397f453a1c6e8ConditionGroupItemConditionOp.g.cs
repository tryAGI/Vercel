
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKSharedfaa397f453a1c6e8ConditionGroupItemConditionOp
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
    public static class AutoSDKSharedfaa397f453a1c6e8ConditionGroupItemConditionOpExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedfaa397f453a1c6e8ConditionGroupItemConditionOp value)
        {
            return value switch
            {
                AutoSDKSharedfaa397f453a1c6e8ConditionGroupItemConditionOp.Eq => "eq",
                AutoSDKSharedfaa397f453a1c6e8ConditionGroupItemConditionOp.Ex => "ex",
                AutoSDKSharedfaa397f453a1c6e8ConditionGroupItemConditionOp.Gt => "gt",
                AutoSDKSharedfaa397f453a1c6e8ConditionGroupItemConditionOp.Gte => "gte",
                AutoSDKSharedfaa397f453a1c6e8ConditionGroupItemConditionOp.Inc => "inc",
                AutoSDKSharedfaa397f453a1c6e8ConditionGroupItemConditionOp.List => "list",
                AutoSDKSharedfaa397f453a1c6e8ConditionGroupItemConditionOp.Lt => "lt",
                AutoSDKSharedfaa397f453a1c6e8ConditionGroupItemConditionOp.Lte => "lte",
                AutoSDKSharedfaa397f453a1c6e8ConditionGroupItemConditionOp.Neq => "neq",
                AutoSDKSharedfaa397f453a1c6e8ConditionGroupItemConditionOp.Nex => "nex",
                AutoSDKSharedfaa397f453a1c6e8ConditionGroupItemConditionOp.Ninc => "ninc",
                AutoSDKSharedfaa397f453a1c6e8ConditionGroupItemConditionOp.Pre => "pre",
                AutoSDKSharedfaa397f453a1c6e8ConditionGroupItemConditionOp.Re => "re",
                AutoSDKSharedfaa397f453a1c6e8ConditionGroupItemConditionOp.Sub => "sub",
                AutoSDKSharedfaa397f453a1c6e8ConditionGroupItemConditionOp.Suf => "suf",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedfaa397f453a1c6e8ConditionGroupItemConditionOp? ToEnum(string value)
        {
            return value switch
            {
                "eq" => AutoSDKSharedfaa397f453a1c6e8ConditionGroupItemConditionOp.Eq,
                "ex" => AutoSDKSharedfaa397f453a1c6e8ConditionGroupItemConditionOp.Ex,
                "gt" => AutoSDKSharedfaa397f453a1c6e8ConditionGroupItemConditionOp.Gt,
                "gte" => AutoSDKSharedfaa397f453a1c6e8ConditionGroupItemConditionOp.Gte,
                "inc" => AutoSDKSharedfaa397f453a1c6e8ConditionGroupItemConditionOp.Inc,
                "list" => AutoSDKSharedfaa397f453a1c6e8ConditionGroupItemConditionOp.List,
                "lt" => AutoSDKSharedfaa397f453a1c6e8ConditionGroupItemConditionOp.Lt,
                "lte" => AutoSDKSharedfaa397f453a1c6e8ConditionGroupItemConditionOp.Lte,
                "neq" => AutoSDKSharedfaa397f453a1c6e8ConditionGroupItemConditionOp.Neq,
                "nex" => AutoSDKSharedfaa397f453a1c6e8ConditionGroupItemConditionOp.Nex,
                "ninc" => AutoSDKSharedfaa397f453a1c6e8ConditionGroupItemConditionOp.Ninc,
                "pre" => AutoSDKSharedfaa397f453a1c6e8ConditionGroupItemConditionOp.Pre,
                "re" => AutoSDKSharedfaa397f453a1c6e8ConditionGroupItemConditionOp.Re,
                "sub" => AutoSDKSharedfaa397f453a1c6e8ConditionGroupItemConditionOp.Sub,
                "suf" => AutoSDKSharedfaa397f453a1c6e8ConditionGroupItemConditionOp.Suf,
                _ => null,
            };
        }
    }
}