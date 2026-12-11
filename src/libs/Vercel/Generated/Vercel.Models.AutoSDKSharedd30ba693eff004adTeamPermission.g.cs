
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoSDKSharedd30ba693eff004adTeamPermission
    {
        /// <summary>
        ///
        /// </summary>
        AiGatewayBudgetManager,
        /// <summary>
        ///
        /// </summary>
        AiGatewayCredits,
        /// <summary>
        ///
        /// </summary>
        AiGatewaySettings,
        /// <summary>
        ///
        /// </summary>
        AiGatewayTranscriptsManager,
        /// <summary>
        ///
        /// </summary>
        AiGatewayTranscriptsViewer,
        /// <summary>
        ///
        /// </summary>
        AiGatewayUser,
        /// <summary>
        ///
        /// </summary>
        AiTranscriptsFromTeamViewer,
        /// <summary>
        ///
        /// </summary>
        ConnectorManager,
        /// <summary>
        ///
        /// </summary>
        ConnectorProjectDeveloper,
        /// <summary>
        ///
        /// </summary>
        CreateProject,
        /// <summary>
        ///
        /// </summary>
        EnvVariableManager,
        /// <summary>
        ///
        /// </summary>
        EnvironmentManager,
        /// <summary>
        ///
        /// </summary>
        FullProductionDeployment,
        /// <summary>
        ///
        /// </summary>
        IntegrationManager,
        /// <summary>
        ///
        /// </summary>
        OrgAdmin,
        /// <summary>
        ///
        /// </summary>
        OrgViewer,
        /// <summary>
        ///
        /// </summary>
        UsageViewer,
        /// <summary>
        ///
        /// </summary>
        V0Builder,
        /// <summary>
        ///
        /// </summary>
        V0Chatter,
        /// <summary>
        ///
        /// </summary>
        V0Viewer,
        /// <summary>
        ///
        /// </summary>
        WorkflowDecryptor,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKSharedd30ba693eff004adTeamPermissionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKSharedd30ba693eff004adTeamPermission value)
        {
            return value switch
            {
                AutoSDKSharedd30ba693eff004adTeamPermission.AiGatewayBudgetManager => "AiGatewayBudgetManager",
                AutoSDKSharedd30ba693eff004adTeamPermission.AiGatewayCredits => "AiGatewayCredits",
                AutoSDKSharedd30ba693eff004adTeamPermission.AiGatewaySettings => "AiGatewaySettings",
                AutoSDKSharedd30ba693eff004adTeamPermission.AiGatewayTranscriptsManager => "AiGatewayTranscriptsManager",
                AutoSDKSharedd30ba693eff004adTeamPermission.AiGatewayTranscriptsViewer => "AiGatewayTranscriptsViewer",
                AutoSDKSharedd30ba693eff004adTeamPermission.AiGatewayUser => "AiGatewayUser",
                AutoSDKSharedd30ba693eff004adTeamPermission.AiTranscriptsFromTeamViewer => "AiTranscriptsFromTeamViewer",
                AutoSDKSharedd30ba693eff004adTeamPermission.ConnectorManager => "ConnectorManager",
                AutoSDKSharedd30ba693eff004adTeamPermission.ConnectorProjectDeveloper => "ConnectorProjectDeveloper",
                AutoSDKSharedd30ba693eff004adTeamPermission.CreateProject => "CreateProject",
                AutoSDKSharedd30ba693eff004adTeamPermission.EnvVariableManager => "EnvVariableManager",
                AutoSDKSharedd30ba693eff004adTeamPermission.EnvironmentManager => "EnvironmentManager",
                AutoSDKSharedd30ba693eff004adTeamPermission.FullProductionDeployment => "FullProductionDeployment",
                AutoSDKSharedd30ba693eff004adTeamPermission.IntegrationManager => "IntegrationManager",
                AutoSDKSharedd30ba693eff004adTeamPermission.OrgAdmin => "OrgAdmin",
                AutoSDKSharedd30ba693eff004adTeamPermission.OrgViewer => "OrgViewer",
                AutoSDKSharedd30ba693eff004adTeamPermission.UsageViewer => "UsageViewer",
                AutoSDKSharedd30ba693eff004adTeamPermission.V0Builder => "V0Builder",
                AutoSDKSharedd30ba693eff004adTeamPermission.V0Chatter => "V0Chatter",
                AutoSDKSharedd30ba693eff004adTeamPermission.V0Viewer => "V0Viewer",
                AutoSDKSharedd30ba693eff004adTeamPermission.WorkflowDecryptor => "WorkflowDecryptor",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKSharedd30ba693eff004adTeamPermission? ToEnum(string value)
        {
            return value switch
            {
                "AiGatewayBudgetManager" => AutoSDKSharedd30ba693eff004adTeamPermission.AiGatewayBudgetManager,
                "AiGatewayCredits" => AutoSDKSharedd30ba693eff004adTeamPermission.AiGatewayCredits,
                "AiGatewaySettings" => AutoSDKSharedd30ba693eff004adTeamPermission.AiGatewaySettings,
                "AiGatewayTranscriptsManager" => AutoSDKSharedd30ba693eff004adTeamPermission.AiGatewayTranscriptsManager,
                "AiGatewayTranscriptsViewer" => AutoSDKSharedd30ba693eff004adTeamPermission.AiGatewayTranscriptsViewer,
                "AiGatewayUser" => AutoSDKSharedd30ba693eff004adTeamPermission.AiGatewayUser,
                "AiTranscriptsFromTeamViewer" => AutoSDKSharedd30ba693eff004adTeamPermission.AiTranscriptsFromTeamViewer,
                "ConnectorManager" => AutoSDKSharedd30ba693eff004adTeamPermission.ConnectorManager,
                "ConnectorProjectDeveloper" => AutoSDKSharedd30ba693eff004adTeamPermission.ConnectorProjectDeveloper,
                "CreateProject" => AutoSDKSharedd30ba693eff004adTeamPermission.CreateProject,
                "EnvVariableManager" => AutoSDKSharedd30ba693eff004adTeamPermission.EnvVariableManager,
                "EnvironmentManager" => AutoSDKSharedd30ba693eff004adTeamPermission.EnvironmentManager,
                "FullProductionDeployment" => AutoSDKSharedd30ba693eff004adTeamPermission.FullProductionDeployment,
                "IntegrationManager" => AutoSDKSharedd30ba693eff004adTeamPermission.IntegrationManager,
                "OrgAdmin" => AutoSDKSharedd30ba693eff004adTeamPermission.OrgAdmin,
                "OrgViewer" => AutoSDKSharedd30ba693eff004adTeamPermission.OrgViewer,
                "UsageViewer" => AutoSDKSharedd30ba693eff004adTeamPermission.UsageViewer,
                "V0Builder" => AutoSDKSharedd30ba693eff004adTeamPermission.V0Builder,
                "V0Chatter" => AutoSDKSharedd30ba693eff004adTeamPermission.V0Chatter,
                "V0Viewer" => AutoSDKSharedd30ba693eff004adTeamPermission.V0Viewer,
                "WorkflowDecryptor" => AutoSDKSharedd30ba693eff004adTeamPermission.WorkflowDecryptor,
                _ => null,
            };
        }
    }
}