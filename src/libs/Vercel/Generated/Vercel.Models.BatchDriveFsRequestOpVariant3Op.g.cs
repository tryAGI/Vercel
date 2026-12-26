
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Renames a path.
    /// </summary>
    public enum BatchDriveFsRequestOpVariant3Op
    {
        /// <summary>
        ///
        /// </summary>
        Rename,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class BatchDriveFsRequestOpVariant3OpExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BatchDriveFsRequestOpVariant3Op value)
        {
            return value switch
            {
                BatchDriveFsRequestOpVariant3Op.Rename => "rename",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BatchDriveFsRequestOpVariant3Op? ToEnum(string value)
        {
            return value switch
            {
                "rename" => BatchDriveFsRequestOpVariant3Op.Rename,
                _ => null,
            };
        }
    }
}