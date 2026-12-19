
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKSharedd7a4595290a1a84dChangeCreatorType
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
    public static class AutoSDKSharedd7a4595290a1a84dChangeCreatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedd7a4595290a1a84dChangeCreatorType value)
        {
            return value switch
            {
                AutoSDKSharedd7a4595290a1a84dChangeCreatorType.App => "app",
                AutoSDKSharedd7a4595290a1a84dChangeCreatorType.Integration => "integration",
                AutoSDKSharedd7a4595290a1a84dChangeCreatorType.Project => "project",
                AutoSDKSharedd7a4595290a1a84dChangeCreatorType.System => "system",
                AutoSDKSharedd7a4595290a1a84dChangeCreatorType.User => "user",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedd7a4595290a1a84dChangeCreatorType? ToEnum(string value)
        {
            return value switch
            {
                "app" => AutoSDKSharedd7a4595290a1a84dChangeCreatorType.App,
                "integration" => AutoSDKSharedd7a4595290a1a84dChangeCreatorType.Integration,
                "project" => AutoSDKSharedd7a4595290a1a84dChangeCreatorType.Project,
                "system" => AutoSDKSharedd7a4595290a1a84dChangeCreatorType.System,
                "user" => AutoSDKSharedd7a4595290a1a84dChangeCreatorType.User,
                _ => null,
            };
        }
    }
}