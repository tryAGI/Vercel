
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKSharedc5e9e47c6ed00291Variant6Type
    {
        /// <summary>
        ///
        /// </summary>
        Entire,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKSharedc5e9e47c6ed00291Variant6TypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedc5e9e47c6ed00291Variant6Type value)
        {
            return value switch
            {
                AutoSDKSharedc5e9e47c6ed00291Variant6Type.Entire => "entire",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedc5e9e47c6ed00291Variant6Type? ToEnum(string value)
        {
            return value switch
            {
                "entire" => AutoSDKSharedc5e9e47c6ed00291Variant6Type.Entire,
                _ => null,
            };
        }
    }
}