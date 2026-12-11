
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum PerimeterAuthorizedWorkloadWorkloadType
    {
        /// <summary>
        ///
        /// </summary>
        Build,
        /// <summary>
        ///
        /// </summary>
        Ci,
        /// <summary>
        ///
        /// </summary>
        Daemon,
        /// <summary>
        ///
        /// </summary>
        Function,
        /// <summary>
        ///
        /// </summary>
        Sandbox,
        /// <summary>
        ///
        /// </summary>
        Vcr,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PerimeterAuthorizedWorkloadWorkloadTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PerimeterAuthorizedWorkloadWorkloadType value)
        {
            return value switch
            {
                PerimeterAuthorizedWorkloadWorkloadType.Build => "build",
                PerimeterAuthorizedWorkloadWorkloadType.Ci => "ci",
                PerimeterAuthorizedWorkloadWorkloadType.Daemon => "daemon",
                PerimeterAuthorizedWorkloadWorkloadType.Function => "function",
                PerimeterAuthorizedWorkloadWorkloadType.Sandbox => "sandbox",
                PerimeterAuthorizedWorkloadWorkloadType.Vcr => "vcr",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PerimeterAuthorizedWorkloadWorkloadType? ToEnum(string value)
        {
            return value switch
            {
                "build" => PerimeterAuthorizedWorkloadWorkloadType.Build,
                "ci" => PerimeterAuthorizedWorkloadWorkloadType.Ci,
                "daemon" => PerimeterAuthorizedWorkloadWorkloadType.Daemon,
                "function" => PerimeterAuthorizedWorkloadWorkloadType.Function,
                "sandbox" => PerimeterAuthorizedWorkloadWorkloadType.Sandbox,
                "vcr" => PerimeterAuthorizedWorkloadWorkloadType.Vcr,
                _ => null,
            };
        }
    }
}