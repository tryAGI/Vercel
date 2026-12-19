
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKSharedab35da6f13b8ef8eKind
    {
        /// <summary>
        ///
        /// </summary>
        Header,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKSharedab35da6f13b8ef8eKindExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedab35da6f13b8ef8eKind value)
        {
            return value switch
            {
                AutoSDKSharedab35da6f13b8ef8eKind.Header => "header",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedab35da6f13b8ef8eKind? ToEnum(string value)
        {
            return value switch
            {
                "header" => AutoSDKSharedab35da6f13b8ef8eKind.Header,
                _ => null,
            };
        }
    }
}