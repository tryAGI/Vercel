
#nullable enable

namespace Vercel
{
    /// <summary>
    /// The type of the actor.
    /// </summary>
    public enum AutoSDKSharedb0c8db29026070a2Variant3ModifierType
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
    public static class AutoSDKSharedb0c8db29026070a2Variant3ModifierTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedb0c8db29026070a2Variant3ModifierType value)
        {
            return value switch
            {
                AutoSDKSharedb0c8db29026070a2Variant3ModifierType.App => "app",
                AutoSDKSharedb0c8db29026070a2Variant3ModifierType.Integration => "integration",
                AutoSDKSharedb0c8db29026070a2Variant3ModifierType.Project => "project",
                AutoSDKSharedb0c8db29026070a2Variant3ModifierType.System => "system",
                AutoSDKSharedb0c8db29026070a2Variant3ModifierType.User => "user",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedb0c8db29026070a2Variant3ModifierType? ToEnum(string value)
        {
            return value switch
            {
                "app" => AutoSDKSharedb0c8db29026070a2Variant3ModifierType.App,
                "integration" => AutoSDKSharedb0c8db29026070a2Variant3ModifierType.Integration,
                "project" => AutoSDKSharedb0c8db29026070a2Variant3ModifierType.Project,
                "system" => AutoSDKSharedb0c8db29026070a2Variant3ModifierType.System,
                "user" => AutoSDKSharedb0c8db29026070a2Variant3ModifierType.User,
                _ => null,
            };
        }
    }
}