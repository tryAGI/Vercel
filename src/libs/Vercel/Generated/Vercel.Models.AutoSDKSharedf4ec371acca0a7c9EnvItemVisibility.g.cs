
#nullable enable

namespace Vercel
{
    /// <summary>
    /// User-facing config/secret model. When set, authoritative for new code paths. Legacy rows omit this field and callers fall back to existing `type` behavior.
    /// </summary>
    public enum AutoSDKSharedf4ec371acca0a7c9EnvItemVisibility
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
    public static class AutoSDKSharedf4ec371acca0a7c9EnvItemVisibilityExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedf4ec371acca0a7c9EnvItemVisibility value)
        {
            return value switch
            {
                AutoSDKSharedf4ec371acca0a7c9EnvItemVisibility.Config => "config",
                AutoSDKSharedf4ec371acca0a7c9EnvItemVisibility.Secret => "secret",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedf4ec371acca0a7c9EnvItemVisibility? ToEnum(string value)
        {
            return value switch
            {
                "config" => AutoSDKSharedf4ec371acca0a7c9EnvItemVisibility.Config,
                "secret" => AutoSDKSharedf4ec371acca0a7c9EnvItemVisibility.Secret,
                _ => null,
            };
        }
    }
}