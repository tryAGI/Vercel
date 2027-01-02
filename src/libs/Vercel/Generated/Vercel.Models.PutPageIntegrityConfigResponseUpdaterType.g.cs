
#nullable enable

namespace Vercel
{
    /// <summary>
    /// The type of the actor.
    /// </summary>
    public enum PutPageIntegrityConfigResponseUpdaterType
    {
        /// <summary>
        ///
        /// </summary>
        App,
        /// <summary>
        ///
        /// </summary>
        Integration,
        /// <summary>
        ///
        /// </summary>
        Project,
        /// <summary>
        ///
        /// </summary>
        System,
        /// <summary>
        ///
        /// </summary>
        User,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PutPageIntegrityConfigResponseUpdaterTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PutPageIntegrityConfigResponseUpdaterType value)
        {
            return value switch
            {
                PutPageIntegrityConfigResponseUpdaterType.App => "app",
                PutPageIntegrityConfigResponseUpdaterType.Integration => "integration",
                PutPageIntegrityConfigResponseUpdaterType.Project => "project",
                PutPageIntegrityConfigResponseUpdaterType.System => "system",
                PutPageIntegrityConfigResponseUpdaterType.User => "user",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PutPageIntegrityConfigResponseUpdaterType? ToEnum(string value)
        {
            return value switch
            {
                "app" => PutPageIntegrityConfigResponseUpdaterType.App,
                "integration" => PutPageIntegrityConfigResponseUpdaterType.Integration,
                "project" => PutPageIntegrityConfigResponseUpdaterType.Project,
                "system" => PutPageIntegrityConfigResponseUpdaterType.System,
                "user" => PutPageIntegrityConfigResponseUpdaterType.User,
                _ => null,
            };
        }
    }
}