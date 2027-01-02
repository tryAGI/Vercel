
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum GetMicrofrontendsGroupsResponseGroupProjectLinkVariant4Type
    {
        /// <summary>
        ///
        /// </summary>
        Gitlab,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GetMicrofrontendsGroupsResponseGroupProjectLinkVariant4TypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetMicrofrontendsGroupsResponseGroupProjectLinkVariant4Type value)
        {
            return value switch
            {
                GetMicrofrontendsGroupsResponseGroupProjectLinkVariant4Type.Gitlab => "gitlab",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetMicrofrontendsGroupsResponseGroupProjectLinkVariant4Type? ToEnum(string value)
        {
            return value switch
            {
                "gitlab" => GetMicrofrontendsGroupsResponseGroupProjectLinkVariant4Type.Gitlab,
                _ => null,
            };
        }
    }
}