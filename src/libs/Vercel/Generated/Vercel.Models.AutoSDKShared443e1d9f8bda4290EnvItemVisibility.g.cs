
#nullable enable

namespace Vercel
{
    /// <summary>
    /// User-facing config/secret model. When set, authoritative for new code paths. Legacy rows omit this field and callers fall back to existing `type` behavior.
    /// </summary>
    public enum AutoSDKShared443e1d9f8bda4290EnvItemVisibility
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
    public static class AutoSDKShared443e1d9f8bda4290EnvItemVisibilityExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared443e1d9f8bda4290EnvItemVisibility value)
        {
            return value switch
            {
                AutoSDKShared443e1d9f8bda4290EnvItemVisibility.Config => "config",
                AutoSDKShared443e1d9f8bda4290EnvItemVisibility.Secret => "secret",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared443e1d9f8bda4290EnvItemVisibility? ToEnum(string value)
        {
            return value switch
            {
                "config" => AutoSDKShared443e1d9f8bda4290EnvItemVisibility.Config,
                "secret" => AutoSDKShared443e1d9f8bda4290EnvItemVisibility.Secret,
                _ => null,
            };
        }
    }
}