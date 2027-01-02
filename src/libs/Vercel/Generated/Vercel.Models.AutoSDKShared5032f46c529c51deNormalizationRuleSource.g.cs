
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Source of the applied domain rule, or null when no domain rule matched.
    /// </summary>
    public enum AutoSDKShared5032f46c529c51deNormalizationRuleSource
    {
        /// <summary>
        ///
        /// </summary>
        Default,
        /// <summary>
        ///
        /// </summary>
        User,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKShared5032f46c529c51deNormalizationRuleSourceExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared5032f46c529c51deNormalizationRuleSource value)
        {
            return value switch
            {
                AutoSDKShared5032f46c529c51deNormalizationRuleSource.Default => "default",
                AutoSDKShared5032f46c529c51deNormalizationRuleSource.User => "user",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared5032f46c529c51deNormalizationRuleSource? ToEnum(string value)
        {
            return value switch
            {
                "default" => AutoSDKShared5032f46c529c51deNormalizationRuleSource.Default,
                "user" => AutoSDKShared5032f46c529c51deNormalizationRuleSource.User,
                _ => null,
            };
        }
    }
}