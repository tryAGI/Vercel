
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum FilterProjectEnvsResponseVariant1ItemTargetItem
    {
        /// <summary>
        ///
        /// </summary>
        Development,
        /// <summary>
        ///
        /// </summary>
        Preview,
        /// <summary>
        ///
        /// </summary>
        Production,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class FilterProjectEnvsResponseVariant1ItemTargetItemExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this FilterProjectEnvsResponseVariant1ItemTargetItem value)
        {
            return value switch
            {
                FilterProjectEnvsResponseVariant1ItemTargetItem.Development => "development",
                FilterProjectEnvsResponseVariant1ItemTargetItem.Preview => "preview",
                FilterProjectEnvsResponseVariant1ItemTargetItem.Production => "production",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static FilterProjectEnvsResponseVariant1ItemTargetItem? ToEnum(string value)
        {
            return value switch
            {
                "development" => FilterProjectEnvsResponseVariant1ItemTargetItem.Development,
                "preview" => FilterProjectEnvsResponseVariant1ItemTargetItem.Preview,
                "production" => FilterProjectEnvsResponseVariant1ItemTargetItem.Production,
                _ => null,
            };
        }
    }
}