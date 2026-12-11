
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public enum ReadAccessGroupResponseTeamPermission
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
    public static class ReadAccessGroupResponseTeamPermissionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ReadAccessGroupResponseTeamPermission value)
        {
            return value switch
            {
                ReadAccessGroupResponseTeamPermission.AiGatewayBudgetManager => "AiGatewayBudgetManager",
                ReadAccessGroupResponseTeamPermission.AiGatewayCredits => "AiGatewayCredits",
                ReadAccessGroupResponseTeamPermission.AiGatewaySettings => "AiGatewaySettings",
                ReadAccessGroupResponseTeamPermission.AiGatewayTranscriptsManager => "AiGatewayTranscriptsManager",
                ReadAccessGroupResponseTeamPermission.AiGatewayTranscriptsViewer => "AiGatewayTranscriptsViewer",
                ReadAccessGroupResponseTeamPermission.AiGatewayUser => "AiGatewayUser",
                ReadAccessGroupResponseTeamPermission.AiTranscriptsFromTeamViewer => "AiTranscriptsFromTeamViewer",
                ReadAccessGroupResponseTeamPermission.ConnectorManager => "ConnectorManager",
                ReadAccessGroupResponseTeamPermission.ConnectorProjectDeveloper => "ConnectorProjectDeveloper",
                ReadAccessGroupResponseTeamPermission.CreateProject => "CreateProject",
                ReadAccessGroupResponseTeamPermission.EnvVariableManager => "EnvVariableManager",
                ReadAccessGroupResponseTeamPermission.EnvironmentManager => "EnvironmentManager",
                ReadAccessGroupResponseTeamPermission.FullProductionDeployment => "FullProductionDeployment",
                ReadAccessGroupResponseTeamPermission.IntegrationManager => "IntegrationManager",
                ReadAccessGroupResponseTeamPermission.OrgAdmin => "OrgAdmin",
                ReadAccessGroupResponseTeamPermission.OrgViewer => "OrgViewer",
                ReadAccessGroupResponseTeamPermission.UsageViewer => "UsageViewer",
                ReadAccessGroupResponseTeamPermission.V0Builder => "V0Builder",
                ReadAccessGroupResponseTeamPermission.V0Chatter => "V0Chatter",
                ReadAccessGroupResponseTeamPermission.V0Viewer => "V0Viewer",
                ReadAccessGroupResponseTeamPermission.WorkflowDecryptor => "WorkflowDecryptor",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ReadAccessGroupResponseTeamPermission? ToEnum(string value)
        {
            return value switch
            {
                "AiGatewayBudgetManager" => ReadAccessGroupResponseTeamPermission.AiGatewayBudgetManager,
                "AiGatewayCredits" => ReadAccessGroupResponseTeamPermission.AiGatewayCredits,
                "AiGatewaySettings" => ReadAccessGroupResponseTeamPermission.AiGatewaySettings,
                "AiGatewayTranscriptsManager" => ReadAccessGroupResponseTeamPermission.AiGatewayTranscriptsManager,
                "AiGatewayTranscriptsViewer" => ReadAccessGroupResponseTeamPermission.AiGatewayTranscriptsViewer,
                "AiGatewayUser" => ReadAccessGroupResponseTeamPermission.AiGatewayUser,
                "AiTranscriptsFromTeamViewer" => ReadAccessGroupResponseTeamPermission.AiTranscriptsFromTeamViewer,
                "ConnectorManager" => ReadAccessGroupResponseTeamPermission.ConnectorManager,
                "ConnectorProjectDeveloper" => ReadAccessGroupResponseTeamPermission.ConnectorProjectDeveloper,
                "CreateProject" => ReadAccessGroupResponseTeamPermission.CreateProject,
                "EnvVariableManager" => ReadAccessGroupResponseTeamPermission.EnvVariableManager,
                "EnvironmentManager" => ReadAccessGroupResponseTeamPermission.EnvironmentManager,
                "FullProductionDeployment" => ReadAccessGroupResponseTeamPermission.FullProductionDeployment,
                "IntegrationManager" => ReadAccessGroupResponseTeamPermission.IntegrationManager,
                "OrgAdmin" => ReadAccessGroupResponseTeamPermission.OrgAdmin,
                "OrgViewer" => ReadAccessGroupResponseTeamPermission.OrgViewer,
                "UsageViewer" => ReadAccessGroupResponseTeamPermission.UsageViewer,
                "V0Builder" => ReadAccessGroupResponseTeamPermission.V0Builder,
                "V0Chatter" => ReadAccessGroupResponseTeamPermission.V0Chatter,
                "V0Viewer" => ReadAccessGroupResponseTeamPermission.V0Viewer,
                "WorkflowDecryptor" => ReadAccessGroupResponseTeamPermission.WorkflowDecryptor,
                _ => null,
            };
        }
    }
}