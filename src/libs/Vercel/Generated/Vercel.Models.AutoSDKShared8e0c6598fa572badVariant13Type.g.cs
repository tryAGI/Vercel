
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared8e0c6598fa572badVariant13Type
    {
        /// <summary>
        ///
        /// </summary>
        Custom,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKShared8e0c6598fa572badVariant13TypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared8e0c6598fa572badVariant13Type value)
        {
            return value switch
            {
                AutoSDKShared8e0c6598fa572badVariant13Type.Custom => "custom",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared8e0c6598fa572badVariant13Type? ToEnum(string value)
        {
            return value switch
            {
                "custom" => AutoSDKShared8e0c6598fa572badVariant13Type.Custom,
                _ => null,
            };
        }
    }
}