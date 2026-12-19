
#nullable enable

namespace Vercel
{
    /// <summary>
    /// The type of the actor.
    /// </summary>
    public enum AutoSDKShared6b0410b84d032651ModifierType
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
    public static class AutoSDKShared6b0410b84d032651ModifierTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared6b0410b84d032651ModifierType value)
        {
            return value switch
            {
                AutoSDKShared6b0410b84d032651ModifierType.App => "app",
                AutoSDKShared6b0410b84d032651ModifierType.Integration => "integration",
                AutoSDKShared6b0410b84d032651ModifierType.Project => "project",
                AutoSDKShared6b0410b84d032651ModifierType.System => "system",
                AutoSDKShared6b0410b84d032651ModifierType.User => "user",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared6b0410b84d032651ModifierType? ToEnum(string value)
        {
            return value switch
            {
                "app" => AutoSDKShared6b0410b84d032651ModifierType.App,
                "integration" => AutoSDKShared6b0410b84d032651ModifierType.Integration,
                "project" => AutoSDKShared6b0410b84d032651ModifierType.Project,
                "system" => AutoSDKShared6b0410b84d032651ModifierType.System,
                "user" => AutoSDKShared6b0410b84d032651ModifierType.User,
                _ => null,
            };
        }
    }
}