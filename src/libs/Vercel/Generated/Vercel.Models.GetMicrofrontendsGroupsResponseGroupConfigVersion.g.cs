
#nullable enable

namespace Vercel
{
    /// <summary>
    /// The version of the microfrontends config schema.
    /// </summary>
    public enum GetMicrofrontendsGroupsResponseGroupConfigVersion
    {
        /// <summary>
        ///
        /// </summary>
        x1,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GetMicrofrontendsGroupsResponseGroupConfigVersionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetMicrofrontendsGroupsResponseGroupConfigVersion value)
        {
            return value switch
            {
                GetMicrofrontendsGroupsResponseGroupConfigVersion.x1 => "1",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetMicrofrontendsGroupsResponseGroupConfigVersion? ToEnum(string value)
        {
            return value switch
            {
                "1" => GetMicrofrontendsGroupsResponseGroupConfigVersion.x1,
                _ => null,
            };
        }
    }
}