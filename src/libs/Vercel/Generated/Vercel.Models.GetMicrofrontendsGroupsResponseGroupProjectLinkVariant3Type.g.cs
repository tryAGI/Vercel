
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum GetMicrofrontendsGroupsResponseGroupProjectLinkVariant3Type
    {
        /// <summary>
        ///
        /// </summary>
        GithubCustomHost,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GetMicrofrontendsGroupsResponseGroupProjectLinkVariant3TypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetMicrofrontendsGroupsResponseGroupProjectLinkVariant3Type value)
        {
            return value switch
            {
                GetMicrofrontendsGroupsResponseGroupProjectLinkVariant3Type.GithubCustomHost => "github-custom-host",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetMicrofrontendsGroupsResponseGroupProjectLinkVariant3Type? ToEnum(string value)
        {
            return value switch
            {
                "github-custom-host" => GetMicrofrontendsGroupsResponseGroupProjectLinkVariant3Type.GithubCustomHost,
                _ => null,
            };
        }
    }
}