
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared2586402c61a23706ChangeCreatorType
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
    public static class AutoSDKShared2586402c61a23706ChangeCreatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared2586402c61a23706ChangeCreatorType value)
        {
            return value switch
            {
                AutoSDKShared2586402c61a23706ChangeCreatorType.App => "app",
                AutoSDKShared2586402c61a23706ChangeCreatorType.Integration => "integration",
                AutoSDKShared2586402c61a23706ChangeCreatorType.Project => "project",
                AutoSDKShared2586402c61a23706ChangeCreatorType.System => "system",
                AutoSDKShared2586402c61a23706ChangeCreatorType.User => "user",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared2586402c61a23706ChangeCreatorType? ToEnum(string value)
        {
            return value switch
            {
                "app" => AutoSDKShared2586402c61a23706ChangeCreatorType.App,
                "integration" => AutoSDKShared2586402c61a23706ChangeCreatorType.Integration,
                "project" => AutoSDKShared2586402c61a23706ChangeCreatorType.Project,
                "system" => AutoSDKShared2586402c61a23706ChangeCreatorType.System,
                "user" => AutoSDKShared2586402c61a23706ChangeCreatorType.User,
                _ => null,
            };
        }
    }
}