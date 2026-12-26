
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKSharedce6dcd5283e2d777EnvItemType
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
    public static class AutoSDKSharedce6dcd5283e2d777EnvItemTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedce6dcd5283e2d777EnvItemType value)
        {
            return value switch
            {
                AutoSDKSharedce6dcd5283e2d777EnvItemType.Encrypted => "encrypted",
                AutoSDKSharedce6dcd5283e2d777EnvItemType.Plain => "plain",
                AutoSDKSharedce6dcd5283e2d777EnvItemType.Secret => "secret",
                AutoSDKSharedce6dcd5283e2d777EnvItemType.Sensitive => "sensitive",
                AutoSDKSharedce6dcd5283e2d777EnvItemType.System => "system",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedce6dcd5283e2d777EnvItemType? ToEnum(string value)
        {
            return value switch
            {
                "encrypted" => AutoSDKSharedce6dcd5283e2d777EnvItemType.Encrypted,
                "plain" => AutoSDKSharedce6dcd5283e2d777EnvItemType.Plain,
                "secret" => AutoSDKSharedce6dcd5283e2d777EnvItemType.Secret,
                "sensitive" => AutoSDKSharedce6dcd5283e2d777EnvItemType.Sensitive,
                "system" => AutoSDKSharedce6dcd5283e2d777EnvItemType.System,
                _ => null,
            };
        }
    }
}