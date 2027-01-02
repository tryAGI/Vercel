
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Removes a path.
    /// </summary>
    public enum BatchDriveFsRequestOpVariant2Op
    {
        /// <summary>
        ///
        /// </summary>
        Rm,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class BatchDriveFsRequestOpVariant2OpExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BatchDriveFsRequestOpVariant2Op value)
        {
            return value switch
            {
                BatchDriveFsRequestOpVariant2Op.Rm => "rm",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BatchDriveFsRequestOpVariant2Op? ToEnum(string value)
        {
            return value switch
            {
                "rm" => BatchDriveFsRequestOpVariant2Op.Rm,
                _ => null,
            };
        }
    }
}