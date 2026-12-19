
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Rolling releases v2 owns the project<br/>
    /// Example: v2
    /// </summary>
    public enum GetRollingReleaseV2ResponseVariant2Version
    {
        /// <summary>
        ///
        /// </summary>
        V2,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GetRollingReleaseV2ResponseVariant2VersionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetRollingReleaseV2ResponseVariant2Version value)
        {
            return value switch
            {
                GetRollingReleaseV2ResponseVariant2Version.V2 => "v2",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetRollingReleaseV2ResponseVariant2Version? ToEnum(string value)
        {
            return value switch
            {
                "v2" => GetRollingReleaseV2ResponseVariant2Version.V2,
                _ => null,
            };
        }
    }
}