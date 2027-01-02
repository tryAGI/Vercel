
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum GetMicrofrontendsGroupsResponseGroupProjectLinkVariant6Type
    {
        /// <summary>
        ///
        /// </summary>
        Vercel,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GetMicrofrontendsGroupsResponseGroupProjectLinkVariant6TypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetMicrofrontendsGroupsResponseGroupProjectLinkVariant6Type value)
        {
            return value switch
            {
                GetMicrofrontendsGroupsResponseGroupProjectLinkVariant6Type.Vercel => "vercel",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetMicrofrontendsGroupsResponseGroupProjectLinkVariant6Type? ToEnum(string value)
        {
            return value switch
            {
                "vercel" => GetMicrofrontendsGroupsResponseGroupProjectLinkVariant6Type.Vercel,
                _ => null,
            };
        }
    }
}