
#nullable enable

namespace Vercel
{
    /// <summary>
    /// User-facing config/secret model. When set, authoritative for new code paths. Legacy rows omit this field and callers fall back to existing `type` behavior.
    /// </summary>
    public enum AutoSDKShared6dd2226d42ecbe40Visibility
    {
        /// <summary>
        ///
        /// </summary>
        Config,
        /// <summary>
        ///
        /// </summary>
        Secret,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKShared6dd2226d42ecbe40VisibilityExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared6dd2226d42ecbe40Visibility value)
        {
            return value switch
            {
                AutoSDKShared6dd2226d42ecbe40Visibility.Config => "config",
                AutoSDKShared6dd2226d42ecbe40Visibility.Secret => "secret",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared6dd2226d42ecbe40Visibility? ToEnum(string value)
        {
            return value switch
            {
                "config" => AutoSDKShared6dd2226d42ecbe40Visibility.Config,
                "secret" => AutoSDKShared6dd2226d42ecbe40Visibility.Secret,
                _ => null,
            };
        }
    }
}