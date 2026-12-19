
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKSharedb752ff3299ecdcf8Variant3FileStructure
    {
        /// <summary>
        ///
        /// </summary>
        Hive,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKSharedb752ff3299ecdcf8Variant3FileStructureExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedb752ff3299ecdcf8Variant3FileStructure value)
        {
            return value switch
            {
                AutoSDKSharedb752ff3299ecdcf8Variant3FileStructure.Hive => "hive",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedb752ff3299ecdcf8Variant3FileStructure? ToEnum(string value)
        {
            return value switch
            {
                "hive" => AutoSDKSharedb752ff3299ecdcf8Variant3FileStructure.Hive,
                _ => null,
            };
        }
    }
}