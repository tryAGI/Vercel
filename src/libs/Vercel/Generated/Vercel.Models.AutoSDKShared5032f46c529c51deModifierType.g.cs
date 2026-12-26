
#nullable enable

namespace Vercel
{
    /// <summary>
    /// The type of the actor.
    /// </summary>
    public enum AutoSDKShared5032f46c529c51deModifierType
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
    public static class AutoSDKShared5032f46c529c51deModifierTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared5032f46c529c51deModifierType value)
        {
            return value switch
            {
                AutoSDKShared5032f46c529c51deModifierType.App => "app",
                AutoSDKShared5032f46c529c51deModifierType.Integration => "integration",
                AutoSDKShared5032f46c529c51deModifierType.Project => "project",
                AutoSDKShared5032f46c529c51deModifierType.System => "system",
                AutoSDKShared5032f46c529c51deModifierType.User => "user",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared5032f46c529c51deModifierType? ToEnum(string value)
        {
            return value switch
            {
                "app" => AutoSDKShared5032f46c529c51deModifierType.App,
                "integration" => AutoSDKShared5032f46c529c51deModifierType.Integration,
                "project" => AutoSDKShared5032f46c529c51deModifierType.Project,
                "system" => AutoSDKShared5032f46c529c51deModifierType.System,
                "user" => AutoSDKShared5032f46c529c51deModifierType.User,
                _ => null,
            };
        }
    }
}