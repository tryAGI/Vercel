
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum GetMicrofrontendsGroupsResponseGroupProjectLinkVariant8Type
    {
        /// <summary>
        ///
        /// </summary>
        CursorOrigin,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GetMicrofrontendsGroupsResponseGroupProjectLinkVariant8TypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetMicrofrontendsGroupsResponseGroupProjectLinkVariant8Type value)
        {
            return value switch
            {
                GetMicrofrontendsGroupsResponseGroupProjectLinkVariant8Type.CursorOrigin => "cursor-origin",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetMicrofrontendsGroupsResponseGroupProjectLinkVariant8Type? ToEnum(string value)
        {
            return value switch
            {
                "cursor-origin" => GetMicrofrontendsGroupsResponseGroupProjectLinkVariant8Type.CursorOrigin,
                _ => null,
            };
        }
    }
}