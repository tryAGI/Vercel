
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKSharedc94f4f46e9071c6dChangeCreatorType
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
    public static class AutoSDKSharedc94f4f46e9071c6dChangeCreatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedc94f4f46e9071c6dChangeCreatorType value)
        {
            return value switch
            {
                AutoSDKSharedc94f4f46e9071c6dChangeCreatorType.App => "app",
                AutoSDKSharedc94f4f46e9071c6dChangeCreatorType.Integration => "integration",
                AutoSDKSharedc94f4f46e9071c6dChangeCreatorType.Project => "project",
                AutoSDKSharedc94f4f46e9071c6dChangeCreatorType.System => "system",
                AutoSDKSharedc94f4f46e9071c6dChangeCreatorType.User => "user",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedc94f4f46e9071c6dChangeCreatorType? ToEnum(string value)
        {
            return value switch
            {
                "app" => AutoSDKSharedc94f4f46e9071c6dChangeCreatorType.App,
                "integration" => AutoSDKSharedc94f4f46e9071c6dChangeCreatorType.Integration,
                "project" => AutoSDKSharedc94f4f46e9071c6dChangeCreatorType.Project,
                "system" => AutoSDKSharedc94f4f46e9071c6dChangeCreatorType.System,
                "user" => AutoSDKSharedc94f4f46e9071c6dChangeCreatorType.User,
                _ => null,
            };
        }
    }
}