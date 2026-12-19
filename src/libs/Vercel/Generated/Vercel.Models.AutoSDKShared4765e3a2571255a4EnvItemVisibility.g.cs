
#nullable enable

namespace Vercel
{
    /// <summary>
    /// User-facing config/secret model. When set, authoritative for new code paths. Legacy rows omit this field and callers fall back to existing `type` behavior.
    /// </summary>
    public enum AutoSDKShared4765e3a2571255a4EnvItemVisibility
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
    public static class AutoSDKShared4765e3a2571255a4EnvItemVisibilityExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared4765e3a2571255a4EnvItemVisibility value)
        {
            return value switch
            {
                AutoSDKShared4765e3a2571255a4EnvItemVisibility.Config => "config",
                AutoSDKShared4765e3a2571255a4EnvItemVisibility.Secret => "secret",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared4765e3a2571255a4EnvItemVisibility? ToEnum(string value)
        {
            return value switch
            {
                "config" => AutoSDKShared4765e3a2571255a4EnvItemVisibility.Config,
                "secret" => AutoSDKShared4765e3a2571255a4EnvItemVisibility.Secret,
                _ => null,
            };
        }
    }
}