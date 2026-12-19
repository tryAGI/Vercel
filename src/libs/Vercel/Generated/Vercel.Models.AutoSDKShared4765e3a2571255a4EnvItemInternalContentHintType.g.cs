
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared4765e3a2571255a4EnvItemInternalContentHintType
    {
        /// <summary>
        ///
        /// </summary>
        FlagsSecret,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKShared4765e3a2571255a4EnvItemInternalContentHintTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared4765e3a2571255a4EnvItemInternalContentHintType value)
        {
            return value switch
            {
                AutoSDKShared4765e3a2571255a4EnvItemInternalContentHintType.FlagsSecret => "flags-secret",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared4765e3a2571255a4EnvItemInternalContentHintType? ToEnum(string value)
        {
            return value switch
            {
                "flags-secret" => AutoSDKShared4765e3a2571255a4EnvItemInternalContentHintType.FlagsSecret,
                _ => null,
            };
        }
    }
}