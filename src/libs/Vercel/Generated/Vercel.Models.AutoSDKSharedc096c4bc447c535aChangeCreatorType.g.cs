
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKSharedc096c4bc447c535aChangeCreatorType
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
    public static class AutoSDKSharedc096c4bc447c535aChangeCreatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedc096c4bc447c535aChangeCreatorType value)
        {
            return value switch
            {
                AutoSDKSharedc096c4bc447c535aChangeCreatorType.App => "app",
                AutoSDKSharedc096c4bc447c535aChangeCreatorType.Integration => "integration",
                AutoSDKSharedc096c4bc447c535aChangeCreatorType.Project => "project",
                AutoSDKSharedc096c4bc447c535aChangeCreatorType.System => "system",
                AutoSDKSharedc096c4bc447c535aChangeCreatorType.User => "user",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedc096c4bc447c535aChangeCreatorType? ToEnum(string value)
        {
            return value switch
            {
                "app" => AutoSDKSharedc096c4bc447c535aChangeCreatorType.App,
                "integration" => AutoSDKSharedc096c4bc447c535aChangeCreatorType.Integration,
                "project" => AutoSDKSharedc096c4bc447c535aChangeCreatorType.Project,
                "system" => AutoSDKSharedc096c4bc447c535aChangeCreatorType.System,
                "user" => AutoSDKSharedc096c4bc447c535aChangeCreatorType.User,
                _ => null,
            };
        }
    }
}