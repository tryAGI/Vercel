
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Rolling releases v1 owns the project<br/>
    /// Example: v1
    /// </summary>
    public enum GetRollingReleaseV2ResponseVariant1Version
    {
        /// <summary>
        ///
        /// </summary>
        V1,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GetRollingReleaseV2ResponseVariant1VersionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetRollingReleaseV2ResponseVariant1Version value)
        {
            return value switch
            {
                GetRollingReleaseV2ResponseVariant1Version.V1 => "v1",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetRollingReleaseV2ResponseVariant1Version? ToEnum(string value)
        {
            return value switch
            {
                "v1" => GetRollingReleaseV2ResponseVariant1Version.V1,
                _ => null,
            };
        }
    }
}