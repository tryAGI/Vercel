
#nullable enable

namespace Vercel
{
    /// <summary>
    /// The type of the actor.
    /// </summary>
    public enum AutoSDKShared6b0410b84d032651DecisionHistoryItemActorType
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
    public static class AutoSDKShared6b0410b84d032651DecisionHistoryItemActorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared6b0410b84d032651DecisionHistoryItemActorType value)
        {
            return value switch
            {
                AutoSDKShared6b0410b84d032651DecisionHistoryItemActorType.App => "app",
                AutoSDKShared6b0410b84d032651DecisionHistoryItemActorType.Integration => "integration",
                AutoSDKShared6b0410b84d032651DecisionHistoryItemActorType.Project => "project",
                AutoSDKShared6b0410b84d032651DecisionHistoryItemActorType.System => "system",
                AutoSDKShared6b0410b84d032651DecisionHistoryItemActorType.User => "user",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared6b0410b84d032651DecisionHistoryItemActorType? ToEnum(string value)
        {
            return value switch
            {
                "app" => AutoSDKShared6b0410b84d032651DecisionHistoryItemActorType.App,
                "integration" => AutoSDKShared6b0410b84d032651DecisionHistoryItemActorType.Integration,
                "project" => AutoSDKShared6b0410b84d032651DecisionHistoryItemActorType.Project,
                "system" => AutoSDKShared6b0410b84d032651DecisionHistoryItemActorType.System,
                "user" => AutoSDKShared6b0410b84d032651DecisionHistoryItemActorType.User,
                _ => null,
            };
        }
    }
}