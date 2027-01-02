
#nullable enable

namespace Vercel
{
    /// <summary>
    /// The type of the actor.
    /// </summary>
    public enum AutoSDKSharedb0c8db29026070a2Variant1ModifierType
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
    public static class AutoSDKSharedb0c8db29026070a2Variant1ModifierTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedb0c8db29026070a2Variant1ModifierType value)
        {
            return value switch
            {
                AutoSDKSharedb0c8db29026070a2Variant1ModifierType.App => "app",
                AutoSDKSharedb0c8db29026070a2Variant1ModifierType.Integration => "integration",
                AutoSDKSharedb0c8db29026070a2Variant1ModifierType.Project => "project",
                AutoSDKSharedb0c8db29026070a2Variant1ModifierType.System => "system",
                AutoSDKSharedb0c8db29026070a2Variant1ModifierType.User => "user",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedb0c8db29026070a2Variant1ModifierType? ToEnum(string value)
        {
            return value switch
            {
                "app" => AutoSDKSharedb0c8db29026070a2Variant1ModifierType.App,
                "integration" => AutoSDKSharedb0c8db29026070a2Variant1ModifierType.Integration,
                "project" => AutoSDKSharedb0c8db29026070a2Variant1ModifierType.Project,
                "system" => AutoSDKSharedb0c8db29026070a2Variant1ModifierType.System,
                "user" => AutoSDKSharedb0c8db29026070a2Variant1ModifierType.User,
                _ => null,
            };
        }
    }
}