
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared1a7462ddf91cc5e8Variant4FileStructure
    {
        /// <summary>
        ///
        /// </summary>
        Hive,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKShared1a7462ddf91cc5e8Variant4FileStructureExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared1a7462ddf91cc5e8Variant4FileStructure value)
        {
            return value switch
            {
                AutoSDKShared1a7462ddf91cc5e8Variant4FileStructure.Hive => "hive",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared1a7462ddf91cc5e8Variant4FileStructure? ToEnum(string value)
        {
            return value switch
            {
                "hive" => AutoSDKShared1a7462ddf91cc5e8Variant4FileStructure.Hive,
                _ => null,
            };
        }
    }
}