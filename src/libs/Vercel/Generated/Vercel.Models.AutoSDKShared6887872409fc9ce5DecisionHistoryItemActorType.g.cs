
#nullable enable

namespace Vercel
{
    /// <summary>
    /// The type of the actor.
    /// </summary>
    public enum AutoSDKShared6887872409fc9ce5DecisionHistoryItemActorType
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
    public static class AutoSDKShared6887872409fc9ce5DecisionHistoryItemActorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared6887872409fc9ce5DecisionHistoryItemActorType value)
        {
            return value switch
            {
                AutoSDKShared6887872409fc9ce5DecisionHistoryItemActorType.App => "app",
                AutoSDKShared6887872409fc9ce5DecisionHistoryItemActorType.Integration => "integration",
                AutoSDKShared6887872409fc9ce5DecisionHistoryItemActorType.Project => "project",
                AutoSDKShared6887872409fc9ce5DecisionHistoryItemActorType.System => "system",
                AutoSDKShared6887872409fc9ce5DecisionHistoryItemActorType.User => "user",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared6887872409fc9ce5DecisionHistoryItemActorType? ToEnum(string value)
        {
            return value switch
            {
                "app" => AutoSDKShared6887872409fc9ce5DecisionHistoryItemActorType.App,
                "integration" => AutoSDKShared6887872409fc9ce5DecisionHistoryItemActorType.Integration,
                "project" => AutoSDKShared6887872409fc9ce5DecisionHistoryItemActorType.Project,
                "system" => AutoSDKShared6887872409fc9ce5DecisionHistoryItemActorType.System,
                "user" => AutoSDKShared6887872409fc9ce5DecisionHistoryItemActorType.User,
                _ => null,
            };
        }
    }
}