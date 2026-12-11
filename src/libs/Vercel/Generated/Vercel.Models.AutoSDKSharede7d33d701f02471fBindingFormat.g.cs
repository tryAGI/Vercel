
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Generated value shape, must be `"url"`.
    /// </summary>
    public enum AutoSDKSharede7d33d701f02471fBindingFormat
    {
        /// <summary>
        ///
        /// </summary>
        Url,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKSharede7d33d701f02471fBindingFormatExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharede7d33d701f02471fBindingFormat value)
        {
            return value switch
            {
                AutoSDKSharede7d33d701f02471fBindingFormat.Url => "url",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharede7d33d701f02471fBindingFormat? ToEnum(string value)
        {
            return value switch
            {
                "url" => AutoSDKSharede7d33d701f02471fBindingFormat.Url,
                _ => null,
            };
        }
    }
}