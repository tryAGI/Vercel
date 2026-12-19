
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared4765e3a2571255a4EnvItemTarget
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
    public static class AutoSDKShared4765e3a2571255a4EnvItemTargetExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared4765e3a2571255a4EnvItemTarget value)
        {
            return value switch
            {
                AutoSDKShared4765e3a2571255a4EnvItemTarget.Development => "development",
                AutoSDKShared4765e3a2571255a4EnvItemTarget.Preview => "preview",
                AutoSDKShared4765e3a2571255a4EnvItemTarget.Production => "production",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared4765e3a2571255a4EnvItemTarget? ToEnum(string value)
        {
            return value switch
            {
                "development" => AutoSDKShared4765e3a2571255a4EnvItemTarget.Development,
                "preview" => AutoSDKShared4765e3a2571255a4EnvItemTarget.Preview,
                "production" => AutoSDKShared4765e3a2571255a4EnvItemTarget.Production,
                _ => null,
            };
        }
    }
}