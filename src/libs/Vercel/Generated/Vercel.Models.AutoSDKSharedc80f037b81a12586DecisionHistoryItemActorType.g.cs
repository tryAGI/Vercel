
#nullable enable

namespace Vercel
{
    /// <summary>
    /// The type of the actor.
    /// </summary>
    public enum AutoSDKSharedc80f037b81a12586DecisionHistoryItemActorType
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
    public static class AutoSDKSharedc80f037b81a12586DecisionHistoryItemActorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedc80f037b81a12586DecisionHistoryItemActorType value)
        {
            return value switch
            {
                AutoSDKSharedc80f037b81a12586DecisionHistoryItemActorType.App => "app",
                AutoSDKSharedc80f037b81a12586DecisionHistoryItemActorType.Integration => "integration",
                AutoSDKSharedc80f037b81a12586DecisionHistoryItemActorType.Project => "project",
                AutoSDKSharedc80f037b81a12586DecisionHistoryItemActorType.System => "system",
                AutoSDKSharedc80f037b81a12586DecisionHistoryItemActorType.User => "user",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedc80f037b81a12586DecisionHistoryItemActorType? ToEnum(string value)
        {
            return value switch
            {
                "app" => AutoSDKSharedc80f037b81a12586DecisionHistoryItemActorType.App,
                "integration" => AutoSDKSharedc80f037b81a12586DecisionHistoryItemActorType.Integration,
                "project" => AutoSDKSharedc80f037b81a12586DecisionHistoryItemActorType.Project,
                "system" => AutoSDKSharedc80f037b81a12586DecisionHistoryItemActorType.System,
                "user" => AutoSDKSharedc80f037b81a12586DecisionHistoryItemActorType.User,
                _ => null,
            };
        }
    }
}