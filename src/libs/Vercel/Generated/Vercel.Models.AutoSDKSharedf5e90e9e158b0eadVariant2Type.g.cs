
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKSharedf5e90e9e158b0eadVariant2Type
    {
        /// <summary>
        ///
        /// </summary>
        GithubLimited,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKSharedf5e90e9e158b0eadVariant2TypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedf5e90e9e158b0eadVariant2Type value)
        {
            return value switch
            {
                AutoSDKSharedf5e90e9e158b0eadVariant2Type.GithubLimited => "github-limited",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedf5e90e9e158b0eadVariant2Type? ToEnum(string value)
        {
            return value switch
            {
                "github-limited" => AutoSDKSharedf5e90e9e158b0eadVariant2Type.GithubLimited,
                _ => null,
            };
        }
    }
}