
#nullable enable

namespace Vercel
{
    /// <summary>
    /// The type of the actor.
    /// </summary>
    public enum PutPageIntegrityConfigResponseScriptApprovalRulesRuleCreatorType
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
    public static class PutPageIntegrityConfigResponseScriptApprovalRulesRuleCreatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PutPageIntegrityConfigResponseScriptApprovalRulesRuleCreatorType value)
        {
            return value switch
            {
                PutPageIntegrityConfigResponseScriptApprovalRulesRuleCreatorType.App => "app",
                PutPageIntegrityConfigResponseScriptApprovalRulesRuleCreatorType.Integration => "integration",
                PutPageIntegrityConfigResponseScriptApprovalRulesRuleCreatorType.Project => "project",
                PutPageIntegrityConfigResponseScriptApprovalRulesRuleCreatorType.System => "system",
                PutPageIntegrityConfigResponseScriptApprovalRulesRuleCreatorType.User => "user",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PutPageIntegrityConfigResponseScriptApprovalRulesRuleCreatorType? ToEnum(string value)
        {
            return value switch
            {
                "app" => PutPageIntegrityConfigResponseScriptApprovalRulesRuleCreatorType.App,
                "integration" => PutPageIntegrityConfigResponseScriptApprovalRulesRuleCreatorType.Integration,
                "project" => PutPageIntegrityConfigResponseScriptApprovalRulesRuleCreatorType.Project,
                "system" => PutPageIntegrityConfigResponseScriptApprovalRulesRuleCreatorType.System,
                "user" => PutPageIntegrityConfigResponseScriptApprovalRulesRuleCreatorType.User,
                _ => null,
            };
        }
    }
}