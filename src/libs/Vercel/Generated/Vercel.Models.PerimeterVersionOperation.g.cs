
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum PerimeterVersionOperation
    {
        /// <summary>
        ///
        /// </summary>
        Create,
        /// <summary>
        ///
        /// </summary>
        Put,
        /// <summary>
        ///
        /// </summary>
        Rename,
        /// <summary>
        ///
        /// </summary>
        Rollback,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PerimeterVersionOperationExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PerimeterVersionOperation value)
        {
            return value switch
            {
                PerimeterVersionOperation.Create => "create",
                PerimeterVersionOperation.Put => "put",
                PerimeterVersionOperation.Rename => "rename",
                PerimeterVersionOperation.Rollback => "rollback",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PerimeterVersionOperation? ToEnum(string value)
        {
            return value switch
            {
                "create" => PerimeterVersionOperation.Create,
                "put" => PerimeterVersionOperation.Put,
                "rename" => PerimeterVersionOperation.Rename,
                "rollback" => PerimeterVersionOperation.Rollback,
                _ => null,
            };
        }
    }
}