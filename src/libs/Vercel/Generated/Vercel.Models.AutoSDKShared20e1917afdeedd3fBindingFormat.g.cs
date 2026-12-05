
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Generated value shape, must be `"url"`.
    /// </summary>
    public enum AutoSDKShared20e1917afdeedd3fBindingFormat
    {
        /// <summary>
        ///
        /// </summary>
        Url,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKShared20e1917afdeedd3fBindingFormatExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared20e1917afdeedd3fBindingFormat value)
        {
            return value switch
            {
                AutoSDKShared20e1917afdeedd3fBindingFormat.Url => "url",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared20e1917afdeedd3fBindingFormat? ToEnum(string value)
        {
            return value switch
            {
                "url" => AutoSDKShared20e1917afdeedd3fBindingFormat.Url,
                _ => null,
            };
        }
    }
}