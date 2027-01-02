
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKSharedcac7986213d4bb13Variant3AllowlistScope
    {
        /// <summary>
        ///
        /// </summary>
        Origin,
        /// <summary>
        ///
        /// </summary>
        Url,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKSharedcac7986213d4bb13Variant3AllowlistScopeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedcac7986213d4bb13Variant3AllowlistScope value)
        {
            return value switch
            {
                AutoSDKSharedcac7986213d4bb13Variant3AllowlistScope.Origin => "origin",
                AutoSDKSharedcac7986213d4bb13Variant3AllowlistScope.Url => "url",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedcac7986213d4bb13Variant3AllowlistScope? ToEnum(string value)
        {
            return value switch
            {
                "origin" => AutoSDKSharedcac7986213d4bb13Variant3AllowlistScope.Origin,
                "url" => AutoSDKSharedcac7986213d4bb13Variant3AllowlistScope.Url,
                _ => null,
            };
        }
    }
}