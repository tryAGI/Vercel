
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKSharedf4ec371acca0a7c9EnvItemInternalContentHintType
    {
        /// <summary>
        ///
        /// </summary>
        FlagsSecret,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKSharedf4ec371acca0a7c9EnvItemInternalContentHintTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedf4ec371acca0a7c9EnvItemInternalContentHintType value)
        {
            return value switch
            {
                AutoSDKSharedf4ec371acca0a7c9EnvItemInternalContentHintType.FlagsSecret => "flags-secret",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedf4ec371acca0a7c9EnvItemInternalContentHintType? ToEnum(string value)
        {
            return value switch
            {
                "flags-secret" => AutoSDKSharedf4ec371acca0a7c9EnvItemInternalContentHintType.FlagsSecret,
                _ => null,
            };
        }
    }
}