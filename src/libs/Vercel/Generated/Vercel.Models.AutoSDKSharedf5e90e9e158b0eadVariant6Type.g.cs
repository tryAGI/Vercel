
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKSharedf5e90e9e158b0eadVariant6Type
    {
        /// <summary>
        ///
        /// </summary>
        Vercel,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKSharedf5e90e9e158b0eadVariant6TypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedf5e90e9e158b0eadVariant6Type value)
        {
            return value switch
            {
                AutoSDKSharedf5e90e9e158b0eadVariant6Type.Vercel => "vercel",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedf5e90e9e158b0eadVariant6Type? ToEnum(string value)
        {
            return value switch
            {
                "vercel" => AutoSDKSharedf5e90e9e158b0eadVariant6Type.Vercel,
                _ => null,
            };
        }
    }
}