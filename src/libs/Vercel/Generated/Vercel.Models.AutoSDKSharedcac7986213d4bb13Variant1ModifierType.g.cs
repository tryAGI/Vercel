
#nullable enable

namespace Vercel
{
    /// <summary>
    /// The type of the actor.
    /// </summary>
    public enum AutoSDKSharedcac7986213d4bb13Variant1ModifierType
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
    public static class AutoSDKSharedcac7986213d4bb13Variant1ModifierTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedcac7986213d4bb13Variant1ModifierType value)
        {
            return value switch
            {
                AutoSDKSharedcac7986213d4bb13Variant1ModifierType.App => "app",
                AutoSDKSharedcac7986213d4bb13Variant1ModifierType.Integration => "integration",
                AutoSDKSharedcac7986213d4bb13Variant1ModifierType.Project => "project",
                AutoSDKSharedcac7986213d4bb13Variant1ModifierType.System => "system",
                AutoSDKSharedcac7986213d4bb13Variant1ModifierType.User => "user",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedcac7986213d4bb13Variant1ModifierType? ToEnum(string value)
        {
            return value switch
            {
                "app" => AutoSDKSharedcac7986213d4bb13Variant1ModifierType.App,
                "integration" => AutoSDKSharedcac7986213d4bb13Variant1ModifierType.Integration,
                "project" => AutoSDKSharedcac7986213d4bb13Variant1ModifierType.Project,
                "system" => AutoSDKSharedcac7986213d4bb13Variant1ModifierType.System,
                "user" => AutoSDKSharedcac7986213d4bb13Variant1ModifierType.User,
                _ => null,
            };
        }
    }
}