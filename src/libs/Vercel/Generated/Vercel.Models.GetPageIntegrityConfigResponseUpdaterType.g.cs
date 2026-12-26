
#nullable enable

namespace Vercel
{
    /// <summary>
    /// The type of the actor.
    /// </summary>
    public enum GetPageIntegrityConfigResponseUpdaterType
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
    public static class GetPageIntegrityConfigResponseUpdaterTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetPageIntegrityConfigResponseUpdaterType value)
        {
            return value switch
            {
                GetPageIntegrityConfigResponseUpdaterType.App => "app",
                GetPageIntegrityConfigResponseUpdaterType.Integration => "integration",
                GetPageIntegrityConfigResponseUpdaterType.Project => "project",
                GetPageIntegrityConfigResponseUpdaterType.System => "system",
                GetPageIntegrityConfigResponseUpdaterType.User => "user",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetPageIntegrityConfigResponseUpdaterType? ToEnum(string value)
        {
            return value switch
            {
                "app" => GetPageIntegrityConfigResponseUpdaterType.App,
                "integration" => GetPageIntegrityConfigResponseUpdaterType.Integration,
                "project" => GetPageIntegrityConfigResponseUpdaterType.Project,
                "system" => GetPageIntegrityConfigResponseUpdaterType.System,
                "user" => GetPageIntegrityConfigResponseUpdaterType.User,
                _ => null,
            };
        }
    }
}