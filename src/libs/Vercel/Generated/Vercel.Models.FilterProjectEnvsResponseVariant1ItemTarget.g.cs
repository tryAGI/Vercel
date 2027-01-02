
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum FilterProjectEnvsResponseVariant1ItemTarget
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
    public static class FilterProjectEnvsResponseVariant1ItemTargetExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this FilterProjectEnvsResponseVariant1ItemTarget value)
        {
            return value switch
            {
                FilterProjectEnvsResponseVariant1ItemTarget.Development => "development",
                FilterProjectEnvsResponseVariant1ItemTarget.Preview => "preview",
                FilterProjectEnvsResponseVariant1ItemTarget.Production => "production",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static FilterProjectEnvsResponseVariant1ItemTarget? ToEnum(string value)
        {
            return value switch
            {
                "development" => FilterProjectEnvsResponseVariant1ItemTarget.Development,
                "preview" => FilterProjectEnvsResponseVariant1ItemTarget.Preview,
                "production" => FilterProjectEnvsResponseVariant1ItemTarget.Production,
                _ => null,
            };
        }
    }
}