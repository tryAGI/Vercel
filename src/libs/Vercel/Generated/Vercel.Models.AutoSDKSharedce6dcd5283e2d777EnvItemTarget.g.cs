
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKSharedce6dcd5283e2d777EnvItemTarget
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
    public static class AutoSDKSharedce6dcd5283e2d777EnvItemTargetExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedce6dcd5283e2d777EnvItemTarget value)
        {
            return value switch
            {
                AutoSDKSharedce6dcd5283e2d777EnvItemTarget.Development => "development",
                AutoSDKSharedce6dcd5283e2d777EnvItemTarget.Preview => "preview",
                AutoSDKSharedce6dcd5283e2d777EnvItemTarget.Production => "production",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedce6dcd5283e2d777EnvItemTarget? ToEnum(string value)
        {
            return value switch
            {
                "development" => AutoSDKSharedce6dcd5283e2d777EnvItemTarget.Development,
                "preview" => AutoSDKSharedce6dcd5283e2d777EnvItemTarget.Preview,
                "production" => AutoSDKSharedce6dcd5283e2d777EnvItemTarget.Production,
                _ => null,
            };
        }
    }
}