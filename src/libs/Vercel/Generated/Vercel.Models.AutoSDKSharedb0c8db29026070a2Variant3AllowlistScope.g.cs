
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKSharedb0c8db29026070a2Variant3AllowlistScope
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
    public static class AutoSDKSharedb0c8db29026070a2Variant3AllowlistScopeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedb0c8db29026070a2Variant3AllowlistScope value)
        {
            return value switch
            {
                AutoSDKSharedb0c8db29026070a2Variant3AllowlistScope.Origin => "origin",
                AutoSDKSharedb0c8db29026070a2Variant3AllowlistScope.Url => "url",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedb0c8db29026070a2Variant3AllowlistScope? ToEnum(string value)
        {
            return value switch
            {
                "origin" => AutoSDKSharedb0c8db29026070a2Variant3AllowlistScope.Origin,
                "url" => AutoSDKSharedb0c8db29026070a2Variant3AllowlistScope.Url,
                _ => null,
            };
        }
    }
}