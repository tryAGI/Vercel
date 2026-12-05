
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared45a5f1569b399a4dConditionConditionGroupItemConditionOp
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
    public static class AutoSDKShared45a5f1569b399a4dConditionConditionGroupItemConditionOpExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared45a5f1569b399a4dConditionConditionGroupItemConditionOp value)
        {
            return value switch
            {
                AutoSDKShared45a5f1569b399a4dConditionConditionGroupItemConditionOp.Eq => "eq",
                AutoSDKShared45a5f1569b399a4dConditionConditionGroupItemConditionOp.Ex => "ex",
                AutoSDKShared45a5f1569b399a4dConditionConditionGroupItemConditionOp.Gt => "gt",
                AutoSDKShared45a5f1569b399a4dConditionConditionGroupItemConditionOp.Gte => "gte",
                AutoSDKShared45a5f1569b399a4dConditionConditionGroupItemConditionOp.Inc => "inc",
                AutoSDKShared45a5f1569b399a4dConditionConditionGroupItemConditionOp.List => "list",
                AutoSDKShared45a5f1569b399a4dConditionConditionGroupItemConditionOp.Lt => "lt",
                AutoSDKShared45a5f1569b399a4dConditionConditionGroupItemConditionOp.Lte => "lte",
                AutoSDKShared45a5f1569b399a4dConditionConditionGroupItemConditionOp.Neq => "neq",
                AutoSDKShared45a5f1569b399a4dConditionConditionGroupItemConditionOp.Nex => "nex",
                AutoSDKShared45a5f1569b399a4dConditionConditionGroupItemConditionOp.Ninc => "ninc",
                AutoSDKShared45a5f1569b399a4dConditionConditionGroupItemConditionOp.Pre => "pre",
                AutoSDKShared45a5f1569b399a4dConditionConditionGroupItemConditionOp.Re => "re",
                AutoSDKShared45a5f1569b399a4dConditionConditionGroupItemConditionOp.Sub => "sub",
                AutoSDKShared45a5f1569b399a4dConditionConditionGroupItemConditionOp.Suf => "suf",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared45a5f1569b399a4dConditionConditionGroupItemConditionOp? ToEnum(string value)
        {
            return value switch
            {
                "eq" => AutoSDKShared45a5f1569b399a4dConditionConditionGroupItemConditionOp.Eq,
                "ex" => AutoSDKShared45a5f1569b399a4dConditionConditionGroupItemConditionOp.Ex,
                "gt" => AutoSDKShared45a5f1569b399a4dConditionConditionGroupItemConditionOp.Gt,
                "gte" => AutoSDKShared45a5f1569b399a4dConditionConditionGroupItemConditionOp.Gte,
                "inc" => AutoSDKShared45a5f1569b399a4dConditionConditionGroupItemConditionOp.Inc,
                "list" => AutoSDKShared45a5f1569b399a4dConditionConditionGroupItemConditionOp.List,
                "lt" => AutoSDKShared45a5f1569b399a4dConditionConditionGroupItemConditionOp.Lt,
                "lte" => AutoSDKShared45a5f1569b399a4dConditionConditionGroupItemConditionOp.Lte,
                "neq" => AutoSDKShared45a5f1569b399a4dConditionConditionGroupItemConditionOp.Neq,
                "nex" => AutoSDKShared45a5f1569b399a4dConditionConditionGroupItemConditionOp.Nex,
                "ninc" => AutoSDKShared45a5f1569b399a4dConditionConditionGroupItemConditionOp.Ninc,
                "pre" => AutoSDKShared45a5f1569b399a4dConditionConditionGroupItemConditionOp.Pre,
                "re" => AutoSDKShared45a5f1569b399a4dConditionConditionGroupItemConditionOp.Re,
                "sub" => AutoSDKShared45a5f1569b399a4dConditionConditionGroupItemConditionOp.Sub,
                "suf" => AutoSDKShared45a5f1569b399a4dConditionConditionGroupItemConditionOp.Suf,
                _ => null,
            };
        }
    }
}