
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared443e1d9f8bda4290EnvItemType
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
    public static class AutoSDKShared443e1d9f8bda4290EnvItemTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared443e1d9f8bda4290EnvItemType value)
        {
            return value switch
            {
                AutoSDKShared443e1d9f8bda4290EnvItemType.Encrypted => "encrypted",
                AutoSDKShared443e1d9f8bda4290EnvItemType.Plain => "plain",
                AutoSDKShared443e1d9f8bda4290EnvItemType.Secret => "secret",
                AutoSDKShared443e1d9f8bda4290EnvItemType.Sensitive => "sensitive",
                AutoSDKShared443e1d9f8bda4290EnvItemType.System => "system",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared443e1d9f8bda4290EnvItemType? ToEnum(string value)
        {
            return value switch
            {
                "encrypted" => AutoSDKShared443e1d9f8bda4290EnvItemType.Encrypted,
                "plain" => AutoSDKShared443e1d9f8bda4290EnvItemType.Plain,
                "secret" => AutoSDKShared443e1d9f8bda4290EnvItemType.Secret,
                "sensitive" => AutoSDKShared443e1d9f8bda4290EnvItemType.Sensitive,
                "system" => AutoSDKShared443e1d9f8bda4290EnvItemType.System,
                _ => null,
            };
        }
    }
}