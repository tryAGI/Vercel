
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Field to sort snapshots by.<br/>
    /// Default Value: name
    /// </summary>
    public enum ListDriveSnapshotsSortBy
    {
        /// <summary>
        ///
        /// </summary>
        CreatedAt,
        /// <summary>
        ///
        /// </summary>
        Name,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ListDriveSnapshotsSortByExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ListDriveSnapshotsSortBy value)
        {
            return value switch
            {
                ListDriveSnapshotsSortBy.CreatedAt => "createdAt",
                ListDriveSnapshotsSortBy.Name => "name",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ListDriveSnapshotsSortBy? ToEnum(string value)
        {
            return value switch
            {
                "createdAt" => ListDriveSnapshotsSortBy.CreatedAt,
                "name" => ListDriveSnapshotsSortBy.Name,
                _ => null,
            };
        }
    }
}