
#nullable enable

namespace Vercel
{
    /// <summary>
    /// User-facing config/secret model. When set, authoritative for new code paths. Legacy rows omit this field and callers fall back to existing `type` behavior.
    /// </summary>
    public enum FilterProjectEnvsResponseVariant1ItemVisibility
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
    public static class FilterProjectEnvsResponseVariant1ItemVisibilityExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this FilterProjectEnvsResponseVariant1ItemVisibility value)
        {
            return value switch
            {
                FilterProjectEnvsResponseVariant1ItemVisibility.Config => "config",
                FilterProjectEnvsResponseVariant1ItemVisibility.Secret => "secret",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static FilterProjectEnvsResponseVariant1ItemVisibility? ToEnum(string value)
        {
            return value switch
            {
                "config" => FilterProjectEnvsResponseVariant1ItemVisibility.Config,
                "secret" => FilterProjectEnvsResponseVariant1ItemVisibility.Secret,
                _ => null,
            };
        }
    }
}