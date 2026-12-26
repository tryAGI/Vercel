
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Generated value shape, must be `"url"`.
    /// </summary>
    public enum AutoSDKShared3453ac4a2de2f244BindingFormat
    {
        /// <summary>
        ///
        /// </summary>
        Url,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKShared3453ac4a2de2f244BindingFormatExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared3453ac4a2de2f244BindingFormat value)
        {
            return value switch
            {
                AutoSDKShared3453ac4a2de2f244BindingFormat.Url => "url",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared3453ac4a2de2f244BindingFormat? ToEnum(string value)
        {
            return value switch
            {
                "url" => AutoSDKShared3453ac4a2de2f244BindingFormat.Url,
                _ => null,
            };
        }
    }
}