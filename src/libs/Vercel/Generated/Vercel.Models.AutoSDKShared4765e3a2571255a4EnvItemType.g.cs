
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared4765e3a2571255a4EnvItemType
    {
        /// <summary>
        ///
        /// </summary>
        Encrypted,
        /// <summary>
        ///
        /// </summary>
        Plain,
        /// <summary>
        ///
        /// </summary>
        Secret,
        /// <summary>
        ///
        /// </summary>
        Sensitive,
        /// <summary>
        ///
        /// </summary>
        System,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKShared4765e3a2571255a4EnvItemTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared4765e3a2571255a4EnvItemType value)
        {
            return value switch
            {
                AutoSDKShared4765e3a2571255a4EnvItemType.Encrypted => "encrypted",
                AutoSDKShared4765e3a2571255a4EnvItemType.Plain => "plain",
                AutoSDKShared4765e3a2571255a4EnvItemType.Secret => "secret",
                AutoSDKShared4765e3a2571255a4EnvItemType.Sensitive => "sensitive",
                AutoSDKShared4765e3a2571255a4EnvItemType.System => "system",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared4765e3a2571255a4EnvItemType? ToEnum(string value)
        {
            return value switch
            {
                "encrypted" => AutoSDKShared4765e3a2571255a4EnvItemType.Encrypted,
                "plain" => AutoSDKShared4765e3a2571255a4EnvItemType.Plain,
                "secret" => AutoSDKShared4765e3a2571255a4EnvItemType.Secret,
                "sensitive" => AutoSDKShared4765e3a2571255a4EnvItemType.Sensitive,
                "system" => AutoSDKShared4765e3a2571255a4EnvItemType.System,
                _ => null,
            };
        }
    }
}