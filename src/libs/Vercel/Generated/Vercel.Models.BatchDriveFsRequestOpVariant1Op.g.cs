
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Writes a file.
    /// </summary>
    public enum BatchDriveFsRequestOpVariant1Op
    {
        /// <summary>
        ///
        /// </summary>
        Write,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class BatchDriveFsRequestOpVariant1OpExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BatchDriveFsRequestOpVariant1Op value)
        {
            return value switch
            {
                BatchDriveFsRequestOpVariant1Op.Write => "write",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BatchDriveFsRequestOpVariant1Op? ToEnum(string value)
        {
            return value switch
            {
                "write" => BatchDriveFsRequestOpVariant1Op.Write,
                _ => null,
            };
        }
    }
}