
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared6dd2226d42ecbe40Target
    {
        /// <summary>
        ///
        /// </summary>
        Development,
        /// <summary>
        ///
        /// </summary>
        Preview,
        /// <summary>
        ///
        /// </summary>
        Production,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKShared6dd2226d42ecbe40TargetExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared6dd2226d42ecbe40Target value)
        {
            return value switch
            {
                AutoSDKShared6dd2226d42ecbe40Target.Development => "development",
                AutoSDKShared6dd2226d42ecbe40Target.Preview => "preview",
                AutoSDKShared6dd2226d42ecbe40Target.Production => "production",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared6dd2226d42ecbe40Target? ToEnum(string value)
        {
            return value switch
            {
                "development" => AutoSDKShared6dd2226d42ecbe40Target.Development,
                "preview" => AutoSDKShared6dd2226d42ecbe40Target.Preview,
                "production" => AutoSDKShared6dd2226d42ecbe40Target.Production,
                _ => null,
            };
        }
    }
}