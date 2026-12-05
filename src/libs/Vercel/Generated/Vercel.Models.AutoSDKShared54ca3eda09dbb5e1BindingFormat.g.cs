
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Generated value shape, must be `"url"`.
    /// </summary>
    public enum AutoSDKShared54ca3eda09dbb5e1BindingFormat
    {
        /// <summary>
        ///
        /// </summary>
        Url,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKShared54ca3eda09dbb5e1BindingFormatExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared54ca3eda09dbb5e1BindingFormat value)
        {
            return value switch
            {
                AutoSDKShared54ca3eda09dbb5e1BindingFormat.Url => "url",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared54ca3eda09dbb5e1BindingFormat? ToEnum(string value)
        {
            return value switch
            {
                "url" => AutoSDKShared54ca3eda09dbb5e1BindingFormat.Url,
                _ => null,
            };
        }
    }
}