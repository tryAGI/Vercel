
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Sort direction for results.<br/>
    /// Default Value: desc
    /// </summary>
    public enum ListDriveSnapshotsSortOrder
    {
        /// <summary>
        ///
        /// </summary>
        Asc,
        /// <summary>
        ///
        /// </summary>
        Desc,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ListDriveSnapshotsSortOrderExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ListDriveSnapshotsSortOrder value)
        {
            return value switch
            {
                ListDriveSnapshotsSortOrder.Asc => "asc",
                ListDriveSnapshotsSortOrder.Desc => "desc",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ListDriveSnapshotsSortOrder? ToEnum(string value)
        {
            return value switch
            {
                "asc" => ListDriveSnapshotsSortOrder.Asc,
                "desc" => ListDriveSnapshotsSortOrder.Desc,
                _ => null,
            };
        }
    }
}