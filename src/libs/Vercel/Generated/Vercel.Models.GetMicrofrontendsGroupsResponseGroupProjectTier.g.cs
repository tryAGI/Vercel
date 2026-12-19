
#nullable enable

namespace Vercel
{
    /// <summary>
    /// package tier for the project. Undefined when no package applies.
    /// </summary>
    public enum GetMicrofrontendsGroupsResponseGroupProjectTier
    {
        /// <summary>
        ///
        /// </summary>
        Critical,
        /// <summary>
        ///
        /// </summary>
        Priority,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GetMicrofrontendsGroupsResponseGroupProjectTierExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetMicrofrontendsGroupsResponseGroupProjectTier value)
        {
            return value switch
            {
                GetMicrofrontendsGroupsResponseGroupProjectTier.Critical => "critical",
                GetMicrofrontendsGroupsResponseGroupProjectTier.Priority => "priority",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetMicrofrontendsGroupsResponseGroupProjectTier? ToEnum(string value)
        {
            return value switch
            {
                "critical" => GetMicrofrontendsGroupsResponseGroupProjectTier.Critical,
                "priority" => GetMicrofrontendsGroupsResponseGroupProjectTier.Priority,
                _ => null,
            };
        }
    }
}