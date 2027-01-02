
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum GetMicrofrontendsGroupsResponseGroupProjectLinkVariant9Type
    {
        /// <summary>
        ///
        /// </summary>
        Entire,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GetMicrofrontendsGroupsResponseGroupProjectLinkVariant9TypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetMicrofrontendsGroupsResponseGroupProjectLinkVariant9Type value)
        {
            return value switch
            {
                GetMicrofrontendsGroupsResponseGroupProjectLinkVariant9Type.Entire => "entire",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetMicrofrontendsGroupsResponseGroupProjectLinkVariant9Type? ToEnum(string value)
        {
            return value switch
            {
                "entire" => GetMicrofrontendsGroupsResponseGroupProjectLinkVariant9Type.Entire,
                _ => null,
            };
        }
    }
}