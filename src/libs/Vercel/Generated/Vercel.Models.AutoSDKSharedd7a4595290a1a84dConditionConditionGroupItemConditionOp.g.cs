
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKSharedd7a4595290a1a84dConditionConditionGroupItemConditionOp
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
    public static class AutoSDKSharedd7a4595290a1a84dConditionConditionGroupItemConditionOpExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedd7a4595290a1a84dConditionConditionGroupItemConditionOp value)
        {
            return value switch
            {
                AutoSDKSharedd7a4595290a1a84dConditionConditionGroupItemConditionOp.Eq => "eq",
                AutoSDKSharedd7a4595290a1a84dConditionConditionGroupItemConditionOp.Ex => "ex",
                AutoSDKSharedd7a4595290a1a84dConditionConditionGroupItemConditionOp.Gt => "gt",
                AutoSDKSharedd7a4595290a1a84dConditionConditionGroupItemConditionOp.Gte => "gte",
                AutoSDKSharedd7a4595290a1a84dConditionConditionGroupItemConditionOp.Inc => "inc",
                AutoSDKSharedd7a4595290a1a84dConditionConditionGroupItemConditionOp.List => "list",
                AutoSDKSharedd7a4595290a1a84dConditionConditionGroupItemConditionOp.Lt => "lt",
                AutoSDKSharedd7a4595290a1a84dConditionConditionGroupItemConditionOp.Lte => "lte",
                AutoSDKSharedd7a4595290a1a84dConditionConditionGroupItemConditionOp.Neq => "neq",
                AutoSDKSharedd7a4595290a1a84dConditionConditionGroupItemConditionOp.Nex => "nex",
                AutoSDKSharedd7a4595290a1a84dConditionConditionGroupItemConditionOp.Ninc => "ninc",
                AutoSDKSharedd7a4595290a1a84dConditionConditionGroupItemConditionOp.Pre => "pre",
                AutoSDKSharedd7a4595290a1a84dConditionConditionGroupItemConditionOp.Re => "re",
                AutoSDKSharedd7a4595290a1a84dConditionConditionGroupItemConditionOp.Sub => "sub",
                AutoSDKSharedd7a4595290a1a84dConditionConditionGroupItemConditionOp.Suf => "suf",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedd7a4595290a1a84dConditionConditionGroupItemConditionOp? ToEnum(string value)
        {
            return value switch
            {
                "eq" => AutoSDKSharedd7a4595290a1a84dConditionConditionGroupItemConditionOp.Eq,
                "ex" => AutoSDKSharedd7a4595290a1a84dConditionConditionGroupItemConditionOp.Ex,
                "gt" => AutoSDKSharedd7a4595290a1a84dConditionConditionGroupItemConditionOp.Gt,
                "gte" => AutoSDKSharedd7a4595290a1a84dConditionConditionGroupItemConditionOp.Gte,
                "inc" => AutoSDKSharedd7a4595290a1a84dConditionConditionGroupItemConditionOp.Inc,
                "list" => AutoSDKSharedd7a4595290a1a84dConditionConditionGroupItemConditionOp.List,
                "lt" => AutoSDKSharedd7a4595290a1a84dConditionConditionGroupItemConditionOp.Lt,
                "lte" => AutoSDKSharedd7a4595290a1a84dConditionConditionGroupItemConditionOp.Lte,
                "neq" => AutoSDKSharedd7a4595290a1a84dConditionConditionGroupItemConditionOp.Neq,
                "nex" => AutoSDKSharedd7a4595290a1a84dConditionConditionGroupItemConditionOp.Nex,
                "ninc" => AutoSDKSharedd7a4595290a1a84dConditionConditionGroupItemConditionOp.Ninc,
                "pre" => AutoSDKSharedd7a4595290a1a84dConditionConditionGroupItemConditionOp.Pre,
                "re" => AutoSDKSharedd7a4595290a1a84dConditionConditionGroupItemConditionOp.Re,
                "sub" => AutoSDKSharedd7a4595290a1a84dConditionConditionGroupItemConditionOp.Sub,
                "suf" => AutoSDKSharedd7a4595290a1a84dConditionConditionGroupItemConditionOp.Suf,
                _ => null,
            };
        }
    }
}