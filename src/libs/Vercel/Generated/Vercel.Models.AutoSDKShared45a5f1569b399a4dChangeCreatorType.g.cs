
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared45a5f1569b399a4dChangeCreatorType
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
    public static class AutoSDKShared45a5f1569b399a4dChangeCreatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared45a5f1569b399a4dChangeCreatorType value)
        {
            return value switch
            {
                AutoSDKShared45a5f1569b399a4dChangeCreatorType.App => "app",
                AutoSDKShared45a5f1569b399a4dChangeCreatorType.Integration => "integration",
                AutoSDKShared45a5f1569b399a4dChangeCreatorType.Project => "project",
                AutoSDKShared45a5f1569b399a4dChangeCreatorType.System => "system",
                AutoSDKShared45a5f1569b399a4dChangeCreatorType.User => "user",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared45a5f1569b399a4dChangeCreatorType? ToEnum(string value)
        {
            return value switch
            {
                "app" => AutoSDKShared45a5f1569b399a4dChangeCreatorType.App,
                "integration" => AutoSDKShared45a5f1569b399a4dChangeCreatorType.Integration,
                "project" => AutoSDKShared45a5f1569b399a4dChangeCreatorType.Project,
                "system" => AutoSDKShared45a5f1569b399a4dChangeCreatorType.System,
                "user" => AutoSDKShared45a5f1569b399a4dChangeCreatorType.User,
                _ => null,
            };
        }
    }
}