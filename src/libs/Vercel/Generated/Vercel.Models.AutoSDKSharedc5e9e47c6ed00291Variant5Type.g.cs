
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKSharedc5e9e47c6ed00291Variant5Type
    {
        /// <summary>
        ///
        /// </summary>
        CursorOrigin,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKSharedc5e9e47c6ed00291Variant5TypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedc5e9e47c6ed00291Variant5Type value)
        {
            return value switch
            {
                AutoSDKSharedc5e9e47c6ed00291Variant5Type.CursorOrigin => "cursor-origin",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedc5e9e47c6ed00291Variant5Type? ToEnum(string value)
        {
            return value switch
            {
                "cursor-origin" => AutoSDKSharedc5e9e47c6ed00291Variant5Type.CursorOrigin,
                _ => null,
            };
        }
    }
}