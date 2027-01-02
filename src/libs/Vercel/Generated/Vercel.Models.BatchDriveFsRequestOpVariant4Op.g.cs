
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Creates a directory.
    /// </summary>
    public enum BatchDriveFsRequestOpVariant4Op
    {
        /// <summary>
        ///
        /// </summary>
        Mkdir,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class BatchDriveFsRequestOpVariant4OpExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BatchDriveFsRequestOpVariant4Op value)
        {
            return value switch
            {
                BatchDriveFsRequestOpVariant4Op.Mkdir => "mkdir",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BatchDriveFsRequestOpVariant4Op? ToEnum(string value)
        {
            return value switch
            {
                "mkdir" => BatchDriveFsRequestOpVariant4Op.Mkdir,
                _ => null,
            };
        }
    }
}