
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Generated value shape, must be `"url"`.
    /// </summary>
    public enum AutoSDKShared84331d48cfa725c5BindingFormat
    {
        /// <summary>
        ///
        /// </summary>
        Url,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKShared84331d48cfa725c5BindingFormatExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared84331d48cfa725c5BindingFormat value)
        {
            return value switch
            {
                AutoSDKShared84331d48cfa725c5BindingFormat.Url => "url",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared84331d48cfa725c5BindingFormat? ToEnum(string value)
        {
            return value switch
            {
                "url" => AutoSDKShared84331d48cfa725c5BindingFormat.Url,
                _ => null,
            };
        }
    }
}