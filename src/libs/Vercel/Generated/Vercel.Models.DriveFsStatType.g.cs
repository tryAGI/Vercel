
#nullable enable

namespace Vercel
{
    /// <summary>
    /// `other` is a device, socket or pipe.
    /// </summary>
    public enum DriveFsStatType
    {
        /// <summary>
        ///
        /// </summary>
        Dir,
        /// <summary>
        ///
        /// </summary>
        File,
        /// <summary>
        ///
        /// </summary>
        Other,
        /// <summary>
        ///
        /// </summary>
        Symlink,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class DriveFsStatTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this DriveFsStatType value)
        {
            return value switch
            {
                DriveFsStatType.Dir => "dir",
                DriveFsStatType.File => "file",
                DriveFsStatType.Other => "other",
                DriveFsStatType.Symlink => "symlink",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static DriveFsStatType? ToEnum(string value)
        {
            return value switch
            {
                "dir" => DriveFsStatType.Dir,
                "file" => DriveFsStatType.File,
                "other" => DriveFsStatType.Other,
                "symlink" => DriveFsStatType.Symlink,
                _ => null,
            };
        }
    }
}