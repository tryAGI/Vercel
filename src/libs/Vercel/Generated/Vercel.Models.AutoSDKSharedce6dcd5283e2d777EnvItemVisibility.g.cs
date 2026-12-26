
#nullable enable

namespace Vercel
{
    /// <summary>
    /// User-facing config/secret model. When set, authoritative for new code paths. Legacy rows omit this field and callers fall back to existing `type` behavior.
    /// </summary>
    public enum AutoSDKSharedce6dcd5283e2d777EnvItemVisibility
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
    public static class AutoSDKSharedce6dcd5283e2d777EnvItemVisibilityExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedce6dcd5283e2d777EnvItemVisibility value)
        {
            return value switch
            {
                AutoSDKSharedce6dcd5283e2d777EnvItemVisibility.Config => "config",
                AutoSDKSharedce6dcd5283e2d777EnvItemVisibility.Secret => "secret",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedce6dcd5283e2d777EnvItemVisibility? ToEnum(string value)
        {
            return value switch
            {
                "config" => AutoSDKSharedce6dcd5283e2d777EnvItemVisibility.Config,
                "secret" => AutoSDKSharedce6dcd5283e2d777EnvItemVisibility.Secret,
                _ => null,
            };
        }
    }
}