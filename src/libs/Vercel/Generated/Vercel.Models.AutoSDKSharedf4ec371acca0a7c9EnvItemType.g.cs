
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKSharedf4ec371acca0a7c9EnvItemType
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
    public static class AutoSDKSharedf4ec371acca0a7c9EnvItemTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedf4ec371acca0a7c9EnvItemType value)
        {
            return value switch
            {
                AutoSDKSharedf4ec371acca0a7c9EnvItemType.Encrypted => "encrypted",
                AutoSDKSharedf4ec371acca0a7c9EnvItemType.Plain => "plain",
                AutoSDKSharedf4ec371acca0a7c9EnvItemType.Secret => "secret",
                AutoSDKSharedf4ec371acca0a7c9EnvItemType.Sensitive => "sensitive",
                AutoSDKSharedf4ec371acca0a7c9EnvItemType.System => "system",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedf4ec371acca0a7c9EnvItemType? ToEnum(string value)
        {
            return value switch
            {
                "encrypted" => AutoSDKSharedf4ec371acca0a7c9EnvItemType.Encrypted,
                "plain" => AutoSDKSharedf4ec371acca0a7c9EnvItemType.Plain,
                "secret" => AutoSDKSharedf4ec371acca0a7c9EnvItemType.Secret,
                "sensitive" => AutoSDKSharedf4ec371acca0a7c9EnvItemType.Sensitive,
                "system" => AutoSDKSharedf4ec371acca0a7c9EnvItemType.System,
                _ => null,
            };
        }
    }
}