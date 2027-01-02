
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared5032f46c529c51deAllowlistScope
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
    public static class AutoSDKShared5032f46c529c51deAllowlistScopeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared5032f46c529c51deAllowlistScope value)
        {
            return value switch
            {
                AutoSDKShared5032f46c529c51deAllowlistScope.Origin => "origin",
                AutoSDKShared5032f46c529c51deAllowlistScope.Url => "url",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared5032f46c529c51deAllowlistScope? ToEnum(string value)
        {
            return value switch
            {
                "origin" => AutoSDKShared5032f46c529c51deAllowlistScope.Origin,
                "url" => AutoSDKShared5032f46c529c51deAllowlistScope.Url,
                _ => null,
            };
        }
    }
}