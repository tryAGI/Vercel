
#nullable enable

namespace Vercel
{
    /// <summary>
    /// The type of the actor.
    /// </summary>
    public enum GetPageIntegrityConfigResponseScriptApprovalRulesRuleCreatorType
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
    public static class GetPageIntegrityConfigResponseScriptApprovalRulesRuleCreatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetPageIntegrityConfigResponseScriptApprovalRulesRuleCreatorType value)
        {
            return value switch
            {
                GetPageIntegrityConfigResponseScriptApprovalRulesRuleCreatorType.App => "app",
                GetPageIntegrityConfigResponseScriptApprovalRulesRuleCreatorType.Integration => "integration",
                GetPageIntegrityConfigResponseScriptApprovalRulesRuleCreatorType.Project => "project",
                GetPageIntegrityConfigResponseScriptApprovalRulesRuleCreatorType.System => "system",
                GetPageIntegrityConfigResponseScriptApprovalRulesRuleCreatorType.User => "user",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetPageIntegrityConfigResponseScriptApprovalRulesRuleCreatorType? ToEnum(string value)
        {
            return value switch
            {
                "app" => GetPageIntegrityConfigResponseScriptApprovalRulesRuleCreatorType.App,
                "integration" => GetPageIntegrityConfigResponseScriptApprovalRulesRuleCreatorType.Integration,
                "project" => GetPageIntegrityConfigResponseScriptApprovalRulesRuleCreatorType.Project,
                "system" => GetPageIntegrityConfigResponseScriptApprovalRulesRuleCreatorType.System,
                "user" => GetPageIntegrityConfigResponseScriptApprovalRulesRuleCreatorType.User,
                _ => null,
            };
        }
    }
}