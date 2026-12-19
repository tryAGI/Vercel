
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKSharedf4ec371acca0a7c9EnvItemTarget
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
    public static class AutoSDKSharedf4ec371acca0a7c9EnvItemTargetExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedf4ec371acca0a7c9EnvItemTarget value)
        {
            return value switch
            {
                AutoSDKSharedf4ec371acca0a7c9EnvItemTarget.Development => "development",
                AutoSDKSharedf4ec371acca0a7c9EnvItemTarget.Preview => "preview",
                AutoSDKSharedf4ec371acca0a7c9EnvItemTarget.Production => "production",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedf4ec371acca0a7c9EnvItemTarget? ToEnum(string value)
        {
            return value switch
            {
                "development" => AutoSDKSharedf4ec371acca0a7c9EnvItemTarget.Development,
                "preview" => AutoSDKSharedf4ec371acca0a7c9EnvItemTarget.Preview,
                "production" => AutoSDKSharedf4ec371acca0a7c9EnvItemTarget.Production,
                _ => null,
            };
        }
    }
}