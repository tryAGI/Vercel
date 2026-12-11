
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKShared81b28f40f77f376cChangeCreatorType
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
    public static class AutoSDKShared81b28f40f77f376cChangeCreatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared81b28f40f77f376cChangeCreatorType value)
        {
            return value switch
            {
                AutoSDKShared81b28f40f77f376cChangeCreatorType.App => "app",
                AutoSDKShared81b28f40f77f376cChangeCreatorType.Integration => "integration",
                AutoSDKShared81b28f40f77f376cChangeCreatorType.Project => "project",
                AutoSDKShared81b28f40f77f376cChangeCreatorType.System => "system",
                AutoSDKShared81b28f40f77f376cChangeCreatorType.User => "user",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared81b28f40f77f376cChangeCreatorType? ToEnum(string value)
        {
            return value switch
            {
                "app" => AutoSDKShared81b28f40f77f376cChangeCreatorType.App,
                "integration" => AutoSDKShared81b28f40f77f376cChangeCreatorType.Integration,
                "project" => AutoSDKShared81b28f40f77f376cChangeCreatorType.Project,
                "system" => AutoSDKShared81b28f40f77f376cChangeCreatorType.System,
                "user" => AutoSDKShared81b28f40f77f376cChangeCreatorType.User,
                _ => null,
            };
        }
    }
}