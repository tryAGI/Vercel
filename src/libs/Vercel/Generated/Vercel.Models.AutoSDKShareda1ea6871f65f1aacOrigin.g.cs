
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShareda1ea6871f65f1aacOrigin
    {
        /// <summary>
        ///
        /// </summary>
        External,
        /// <summary>
        ///
        /// </summary>
        Vercel,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKShareda1ea6871f65f1aacOriginExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShareda1ea6871f65f1aacOrigin value)
        {
            return value switch
            {
                AutoSDKShareda1ea6871f65f1aacOrigin.External => "external",
                AutoSDKShareda1ea6871f65f1aacOrigin.Vercel => "vercel",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShareda1ea6871f65f1aacOrigin? ToEnum(string value)
        {
            return value switch
            {
                "external" => AutoSDKShareda1ea6871f65f1aacOrigin.External,
                "vercel" => AutoSDKShareda1ea6871f65f1aacOrigin.Vercel,
                _ => null,
            };
        }
    }
}