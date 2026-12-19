
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared8e0c6598fa572badVariant1Type
    {
        /// <summary>
        ///
        /// </summary>
        Github,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKShared8e0c6598fa572badVariant1TypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared8e0c6598fa572badVariant1Type value)
        {
            return value switch
            {
                AutoSDKShared8e0c6598fa572badVariant1Type.Github => "github",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared8e0c6598fa572badVariant1Type? ToEnum(string value)
        {
            return value switch
            {
                "github" => AutoSDKShared8e0c6598fa572badVariant1Type.Github,
                _ => null,
            };
        }
    }
}