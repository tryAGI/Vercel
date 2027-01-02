
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared6dd2226d42ecbe40Type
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
    public static class AutoSDKShared6dd2226d42ecbe40TypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared6dd2226d42ecbe40Type value)
        {
            return value switch
            {
                AutoSDKShared6dd2226d42ecbe40Type.Encrypted => "encrypted",
                AutoSDKShared6dd2226d42ecbe40Type.Plain => "plain",
                AutoSDKShared6dd2226d42ecbe40Type.Secret => "secret",
                AutoSDKShared6dd2226d42ecbe40Type.Sensitive => "sensitive",
                AutoSDKShared6dd2226d42ecbe40Type.System => "system",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared6dd2226d42ecbe40Type? ToEnum(string value)
        {
            return value switch
            {
                "encrypted" => AutoSDKShared6dd2226d42ecbe40Type.Encrypted,
                "plain" => AutoSDKShared6dd2226d42ecbe40Type.Plain,
                "secret" => AutoSDKShared6dd2226d42ecbe40Type.Secret,
                "sensitive" => AutoSDKShared6dd2226d42ecbe40Type.Sensitive,
                "system" => AutoSDKShared6dd2226d42ecbe40Type.System,
                _ => null,
            };
        }
    }
}