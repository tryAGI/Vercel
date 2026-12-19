
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared6dd2226d42ecbe40InternalContentHintType
    {
        /// <summary>
        ///
        /// </summary>
        FlagsSecret,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKShared6dd2226d42ecbe40InternalContentHintTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared6dd2226d42ecbe40InternalContentHintType value)
        {
            return value switch
            {
                AutoSDKShared6dd2226d42ecbe40InternalContentHintType.FlagsSecret => "flags-secret",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared6dd2226d42ecbe40InternalContentHintType? ToEnum(string value)
        {
            return value switch
            {
                "flags-secret" => AutoSDKShared6dd2226d42ecbe40InternalContentHintType.FlagsSecret,
                _ => null,
            };
        }
    }
}