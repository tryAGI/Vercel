
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared8e0c6598fa572badVariant3Type
    {
        /// <summary>
        ///
        /// </summary>
        GithubCustomHost,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKShared8e0c6598fa572badVariant3TypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared8e0c6598fa572badVariant3Type value)
        {
            return value switch
            {
                AutoSDKShared8e0c6598fa572badVariant3Type.GithubCustomHost => "github-custom-host",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared8e0c6598fa572badVariant3Type? ToEnum(string value)
        {
            return value switch
            {
                "github-custom-host" => AutoSDKShared8e0c6598fa572badVariant3Type.GithubCustomHost,
                _ => null,
            };
        }
    }
}