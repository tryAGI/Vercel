
#nullable enable

namespace Vercel
{
    /// <summary>
    /// The name of the event type.<br/>
    /// Example: deployment-created
    /// </summary>
    public enum ListEventTypeName
    {
        /// <summary>
        ///
        /// </summary>
        AccessGroupCreated,
        /// <summary>
        ///
        /// </summary>
        AccessGroupDeleted,
        /// <summary>
        ///
        /// </summary>
        AccessGroupProjectUpdated,
        /// <summary>
        ///
        /// </summary>
        AccessGroupUpdated,
        /// <summary>
        ///
        /// </summary>
        AccessGroupUserAdded,
        /// <summary>
        ///
        /// </summary>
        AccessGroupUserRemoved,
        /// <summary>
        ///
        /// </summary>
        AdminAgenticProvisioningAccountUnlinked,
        /// <summary>
        ///
        /// </summary>
        AdminObservabilityDisabled,
        /// <summary>
        ///
        /// </summary>
        AdminPlanUpdated,
        /// <summary>
        ///
        /// </summary>
        AdminPreviewDeploymentSuffixClear,
        /// <summary>
        ///
        /// </summary>
        AdminProjectTransferRequestCanceled,
        /// <summary>
        ///
        /// </summary>
        AdminSamlIdpMaterialDeleted,
        /// <summary>
        ///
        /// </summary>
        AdminSamlIdpMaterialSet,
        /// <summary>
        ///
        /// </summary>
        AdminSamlLoginProviderChanged,
        /// <summary>
        ///
        /// </summary>
        AdminSamlSpSigningKeyCreated,
        /// <summary>
        ///
        /// </summary>
        AdminSamlSpSigningKeyUpdated,
        /// <summary>
        ///
        /// </summary>
        AdminSecondaryEmailAdded,
        /// <summary>
        ///
        /// </summary>
        AdminSecondaryEmailRemoved,
        /// <summary>
        ///
        /// </summary>
        AdminTeamNameUpdate,
        /// <summary>
        ///
        /// </summary>
        AdminTeamSlugUpdate,
        /// <summary>
        ///
        /// </summary>
        AdminUserDelete,
        /// <summary>
        ///
        /// </summary>
        AdminUserPrimaryEmailUpdated,
        /// <summary>
        ///
        /// </summary>
        AdminUsernameUpdated,
        /// <summary>
        ///
        /// </summary>
        AgenticProvisioningAccountBlocked,
        /// <summary>
        ///
        /// </summary>
        AgenticProvisioningAccountLinked,
        /// <summary>
        ///
        /// </summary>
        AgenticProvisioningAccountRelinked,
        /// <summary>
        ///
        /// </summary>
        AgenticProvisioningAccountUnlinked,
        /// <summary>
        ///
        /// </summary>
        AgenticProvisioningCredentialsRotated,
        /// <summary>
        ///
        /// </summary>
        AgenticProvisioningPlanChanged,
        /// <summary>
        ///
        /// </summary>
        AgenticProvisioningTeamCreated,
        /// <summary>
        ///
        /// </summary>
        AiAgentUsageBilling,
        /// <summary>
        ///
        /// </summary>
        AiAgentUsageBillingConsent,
        /// <summary>
        ///
        /// </summary>
        AiAlertInvestigation,
        /// <summary>
        ///
        /// </summary>
        AiCodeReview,
        /// <summary>
        ///
        /// </summary>
        AiCodeReviewScope,
        /// <summary>
        ///
        /// </summary>
        AiGatewayAccessPolicyCreated,
        /// <summary>
        ///
        /// </summary>
        AiGatewayAccessPolicyDeleted,
        /// <summary>
        ///
        /// </summary>
        AiGatewayAccessPolicyMemberAdded,
        /// <summary>
        ///
        /// </summary>
        AiGatewayAccessPolicyMemberRemoved,
        /// <summary>
        ///
        /// </summary>
        AiGatewayAccessPolicyUpdated,
        /// <summary>
        ///
        /// </summary>
        AiGatewayAiTracingRetentionUpdated,
        /// <summary>
        ///
        /// </summary>
        AiGatewayApiKeyCreated,
        /// <summary>
        ///
        /// </summary>
        AiGatewayApiKeyDeleted,
        /// <summary>
        ///
        /// </summary>
        AiGatewayApiKeyQuotaUpdated,
        /// <summary>
        ///
        /// </summary>
        AiGatewayAutoReloadUpdated,
        /// <summary>
        ///
        /// </summary>
        AiGatewayAutoRouterCreated,
        /// <summary>
        ///
        /// </summary>
        AiGatewayAutoRouterDeleted,
        /// <summary>
        ///
        /// </summary>
        AiGatewayAutoRouterUpdated,
        /// <summary>
        ///
        /// </summary>
        AiGatewayBudgetDefaultUpdated,
        /// <summary>
        ///
        /// </summary>
        AiGatewayByokCredentialCreated,
        /// <summary>
        ///
        /// </summary>
        AiGatewayByokCredentialDeleted,
        /// <summary>
        ///
        /// </summary>
        AiGatewayByokCredentialUpdated,
        /// <summary>
        ///
        /// </summary>
        AiGatewayByokModelMappingsUpdated,
        /// <summary>
        ///
        /// </summary>
        AiGatewayCreditsPurchased,
        /// <summary>
        ///
        /// </summary>
        AiGatewayGuardrailsUpdated,
        /// <summary>
        ///
        /// </summary>
        AiGatewayHeadquartersUpdated,
        /// <summary>
        ///
        /// </summary>
        AiGatewayHipaaComplianceToggled,
        /// <summary>
        ///
        /// </summary>
        AiGatewayInferenceHooksConsentGiven,
        /// <summary>
        ///
        /// </summary>
        AiGatewayInferenceHooksEndpointUpdated,
        /// <summary>
        ///
        /// </summary>
        AiGatewayInferenceHooksHeadersCleared,
        /// <summary>
        ///
        /// </summary>
        AiGatewayInferenceHooksHeadersUpdated,
        /// <summary>
        ///
        /// </summary>
        AiGatewayInferenceHooksOptionChanged,
        /// <summary>
        ///
        /// </summary>
        AiGatewayInferenceHooksPreviousSigningSecretRetired,
        /// <summary>
        ///
        /// </summary>
        AiGatewayInferenceHooksRemoved,
        /// <summary>
        ///
        /// </summary>
        AiGatewayInferenceHooksSettingsUpdated,
        /// <summary>
        ///
        /// </summary>
        AiGatewayInferenceHooksSigningSecretCreated,
        /// <summary>
        ///
        /// </summary>
        AiGatewayInferenceHooksSigningSecretRotated,
        /// <summary>
        ///
        /// </summary>
        AiGatewayInferenceHooksToggled,
        /// <summary>
        ///
        /// </summary>
        AiGatewayInferenceRegionsUpdated,
        /// <summary>
        ///
        /// </summary>
        AiGatewayMemberBudgetChanges,
        /// <summary>
        ///
        /// </summary>
        AiGatewayModelAllowlistModelsUpdated,
        /// <summary>
        ///
        /// </summary>
        AiGatewayModelAllowlistToggled,
        /// <summary>
        ///
        /// </summary>
        AiGatewayModelCatalogAlertSettingsUpdated,
        /// <summary>
        ///
        /// </summary>
        AiGatewayPolicyOverrideUpdated,
        /// <summary>
        ///
        /// </summary>
        AiGatewayPrivateModelCreated,
        /// <summary>
        ///
        /// </summary>
        AiGatewayPrivateModelDeleted,
        /// <summary>
        ///
        /// </summary>
        AiGatewayPrivateModelUpdated,
        /// <summary>
        ///
        /// </summary>
        AiGatewayPrivateProviderCreated,
        /// <summary>
        ///
        /// </summary>
        AiGatewayPrivateProviderDeleted,
        /// <summary>
        ///
        /// </summary>
        AiGatewayPrivateProviderUpdated,
        /// <summary>
        ///
        /// </summary>
        AiGatewayPromptTrainingOptOutToggled,
        /// <summary>
        ///
        /// </summary>
        AiGatewayProviderAllowlistProvidersUpdated,
        /// <summary>
        ///
        /// </summary>
        AiGatewayProviderAllowlistToggled,
        /// <summary>
        ///
        /// </summary>
        AiGatewayRouterArchived,
        /// <summary>
        ///
        /// </summary>
        AiGatewayRouterCreated,
        /// <summary>
        ///
        /// </summary>
        AiGatewayRouterDeleted,
        /// <summary>
        ///
        /// </summary>
        AiGatewayRouterRestored,
        /// <summary>
        ///
        /// </summary>
        AiGatewayRouterUpdated,
        /// <summary>
        ///
        /// </summary>
        AiGatewayRuleCreated,
        /// <summary>
        ///
        /// </summary>
        AiGatewayRuleDeleted,
        /// <summary>
        ///
        /// </summary>
        AiGatewayRuleUpdated,
        /// <summary>
        ///
        /// </summary>
        AiGatewayScopeBudgetUpdated,
        /// <summary>
        ///
        /// </summary>
        AiGatewaySystemCredentialFallbackOptOutToggled,
        /// <summary>
        ///
        /// </summary>
        AiGatewayTranscriptsDefaultDisabled,
        /// <summary>
        ///
        /// </summary>
        AiGatewayTranscriptsDefaultEnabled,
        /// <summary>
        ///
        /// </summary>
        AiGatewayTranscriptsDisabled,
        /// <summary>
        ///
        /// </summary>
        AiGatewayTranscriptsEnabled,
        /// <summary>
        ///
        /// </summary>
        AiGatewayTranscriptsRetentionUpdated,
        /// <summary>
        ///
        /// </summary>
        AiGatewayVirtualModelConfigArchived,
        /// <summary>
        ///
        /// </summary>
        AiGatewayVirtualModelConfigCreated,
        /// <summary>
        ///
        /// </summary>
        AiGatewayVirtualModelConfigDeleted,
        /// <summary>
        ///
        /// </summary>
        AiGatewayVirtualModelConfigRestored,
        /// <summary>
        ///
        /// </summary>
        AiGatewayVirtualModelConfigUpdated,
        /// <summary>
        ///
        /// </summary>
        AiGatewayZeroDataRetentionToggled,
        /// <summary>
        ///
        /// </summary>
        AiOmniagent,
        /// <summary>
        ///
        /// </summary>
        AiSecurityReview,
        /// <summary>
        ///
        /// </summary>
        AiVerification,
        /// <summary>
        ///
        /// </summary>
        AlertGroupAcknowledged,
        /// <summary>
        ///
        /// </summary>
        AlertGroupDetected,
        /// <summary>
        ///
        /// </summary>
        AlertGroupInvestigationCompleted,
        /// <summary>
        ///
        /// </summary>
        AlertGroupInvestigationRequested,
        /// <summary>
        ///
        /// </summary>
        AlertGroupMuteUpdated,
        /// <summary>
        ///
        /// </summary>
        AlertGroupMuted,
        /// <summary>
        ///
        /// </summary>
        AlertGroupPublished,
        /// <summary>
        ///
        /// </summary>
        AlertGroupUnacknowledged,
        /// <summary>
        ///
        /// </summary>
        AlertGroupUnmuted,
        /// <summary>
        ///
        /// </summary>
        AlertInvestigationProjectAllowlistUpdated,
        /// <summary>
        ///
        /// </summary>
        AlertInvestigationSeverityScopeUpdated,
        /// <summary>
        ///
        /// </summary>
        AlertResolved,
        /// <summary>
        ///
        /// </summary>
        AlertRuleCreated,
        /// <summary>
        ///
        /// </summary>
        AlertRuleDeleted,
        /// <summary>
        ///
        /// </summary>
        AlertRuleUpdated,
        /// <summary>
        ///
        /// </summary>
        Alias,
        /// <summary>
        ///
        /// </summary>
        AliasChown,
        /// <summary>
        ///
        /// </summary>
        AliasDelete,
        /// <summary>
        ///
        /// </summary>
        AliasInviteCreated,
        /// <summary>
        ///
        /// </summary>
        AliasInviteJoined,
        /// <summary>
        ///
        /// </summary>
        AliasInviteRevoked,
        /// <summary>
        ///
        /// </summary>
        AliasProtectionBypassCreated,
        /// <summary>
        ///
        /// </summary>
        AliasProtectionBypassException,
        /// <summary>
        ///
        /// </summary>
        AliasProtectionBypassRead,
        /// <summary>
        ///
        /// </summary>
        AliasProtectionBypassRegenerated,
        /// <summary>
        ///
        /// </summary>
        AliasProtectionBypassRevoked,
        /// <summary>
        ///
        /// </summary>
        AliasSystem,
        /// <summary>
        ///
        /// </summary>
        AliasUserScopedAccessDenied,
        /// <summary>
        ///
        /// </summary>
        AliasUserScopedAccessGranted,
        /// <summary>
        ///
        /// </summary>
        AliasUserScopedAccessRequested,
        /// <summary>
        ///
        /// </summary>
        AliasUserScopedAccessRevoked,
        /// <summary>
        ///
        /// </summary>
        AliasesAssigned,
        /// <summary>
        ///
        /// </summary>
        ApiKeyUpdated,
        /// <summary>
        ///
        /// </summary>
        AttackModeDisabled,
        /// <summary>
        ///
        /// </summary>
        AttackModeEnabled,
        /// <summary>
        ///
        /// </summary>
        AuditLogExportDownloaded,
        /// <summary>
        ///
        /// </summary>
        AuditLogExportRequested,
        /// <summary>
        ///
        /// </summary>
        AuthorizationSessionCreated,
        /// <summary>
        ///
        /// </summary>
        AuthorizationSessionRevoked,
        /// <summary>
        ///
        /// </summary>
        AuthorizeGitDeployment,
        /// <summary>
        ///
        /// </summary>
        AutoExposeSystemEnvs,
        /// <summary>
        ///
        /// </summary>
        AutomationApprovalChanged,
        /// <summary>
        ///
        /// </summary>
        Avatar,
        /// <summary>
        ///
        /// </summary>
        BillingSettingsUpdated,
        /// <summary>
        ///
        /// </summary>
        BulkRedirectsSettingsUpdated,
        /// <summary>
        ///
        /// </summary>
        BulkRedirectsVersionPromoted,
        /// <summary>
        ///
        /// </summary>
        BulkRedirectsVersionRestored,
        /// <summary>
        ///
        /// </summary>
        Cert,
        /// <summary>
        ///
        /// </summary>
        CertAutorenew,
        /// <summary>
        ///
        /// </summary>
        CertChown,
        /// <summary>
        ///
        /// </summary>
        CertClone,
        /// <summary>
        ///
        /// </summary>
        CertDelete,
        /// <summary>
        ///
        /// </summary>
        CertRenew,
        /// <summary>
        ///
        /// </summary>
        CertReplace,
        /// <summary>
        ///
        /// </summary>
        CertSystemCreate,
        /// <summary>
        ///
        /// </summary>
        CodeOwnersAssumeOwners,
        /// <summary>
        ///
        /// </summary>
        CodeOwnersConfigUpdated,
        /// <summary>
        ///
        /// </summary>
        ComplianceDocumentDownloaded,
        /// <summary>
        ///
        /// </summary>
        ComplianceDocumentPreviewed,
        /// <summary>
        ///
        /// </summary>
        ComplianceDocumentsBulkDownloaded,
        /// <summary>
        ///
        /// </summary>
        ConcurrentBuildsUpdate,
        /// <summary>
        ///
        /// </summary>
        ConnectApproveConnectorRequest,
        /// <summary>
        ///
        /// </summary>
        ConnectAttachProject,
        /// <summary>
        ///
        /// </summary>
        ConnectBitbucket,
        /// <summary>
        ///
        /// </summary>
        ConnectBitbucketApp,
        /// <summary>
        ///
        /// </summary>
        ConnectBrandingUpdated,
        /// <summary>
        ///
        /// </summary>
        ConnectCancelMcpEventSubscription,
        /// <summary>
        ///
        /// </summary>
        ConnectConfigurationCreated,
        /// <summary>
        ///
        /// </summary>
        ConnectConfigurationDeleted,
        /// <summary>
        ///
        /// </summary>
        ConnectConfigurationLinkUpdated,
        /// <summary>
        ///
        /// </summary>
        ConnectConfigurationLinked,
        /// <summary>
        ///
        /// </summary>
        ConnectConfigurationUnlinked,
        /// <summary>
        ///
        /// </summary>
        ConnectConfigurationUpdated,
        /// <summary>
        ///
        /// </summary>
        ConnectCreateConnector,
        /// <summary>
        ///
        /// </summary>
        ConnectCreateMcpEventSubscription,
        /// <summary>
        ///
        /// </summary>
        ConnectDeleteConnector,
        /// <summary>
        ///
        /// </summary>
        ConnectDeleteConnectorRequest,
        /// <summary>
        ///
        /// </summary>
        ConnectDeleteInstallation,
        /// <summary>
        ///
        /// </summary>
        ConnectDetachProject,
        /// <summary>
        ///
        /// </summary>
        ConnectGithub,
        /// <summary>
        ///
        /// </summary>
        ConnectGithubCustomHost,
        /// <summary>
        ///
        /// </summary>
        ConnectGithubLimited,
        /// <summary>
        ///
        /// </summary>
        ConnectGitlab,
        /// <summary>
        ///
        /// </summary>
        ConnectGitlabApp,
        /// <summary>
        ///
        /// </summary>
        ConnectImportTokens,
        /// <summary>
        ///
        /// </summary>
        ConnectProvisionConnectorRequest,
        /// <summary>
        ///
        /// </summary>
        ConnectRejectConnectorRequest,
        /// <summary>
        ///
        /// </summary>
        ConnectRevokeAllTokens,
        /// <summary>
        ///
        /// </summary>
        ConnectSubmitConnectorRequest,
        /// <summary>
        ///
        /// </summary>
        ConnectUpdateConnector,
        /// <summary>
        ///
        /// </summary>
        ConnectUpdateConnectorRequest,
        /// <summary>
        ///
        /// </summary>
        ConnectUpdateTriggerDestinations,
        /// <summary>
        ///
        /// </summary>
        ConnectUpsertInstallation,
        /// <summary>
        ///
        /// </summary>
        ConnectWithdrawConnectorRequest,
        /// <summary>
        ///
        /// </summary>
        CustomAlertCreated,
        /// <summary>
        ///
        /// </summary>
        CustomAlertDeleted,
        /// <summary>
        ///
        /// </summary>
        CustomAlertUpdated,
        /// <summary>
        ///
        /// </summary>
        CustomEnvironmentsSettingsUpdated,
        /// <summary>
        ///
        /// </summary>
        CustomMetricMetadataDeleted,
        /// <summary>
        ///
        /// </summary>
        CustomMetricMetadataUpdated,
        /// <summary>
        ///
        /// </summary>
        CustomSuffixClear,
        /// <summary>
        ///
        /// </summary>
        CustomSuffixDisable,
        /// <summary>
        ///
        /// </summary>
        CustomSuffixEnable,
        /// <summary>
        ///
        /// </summary>
        CustomSuffixPending,
        /// <summary>
        ///
        /// </summary>
        CustomSuffixReady,
        /// <summary>
        ///
        /// </summary>
        DefaultPasswordProtection,
        /// <summary>
        ///
        /// </summary>
        DefaultSsoProtection,
        /// <summary>
        ///
        /// </summary>
        DeployHookCreated,
        /// <summary>
        ///
        /// </summary>
        DeployHookDeduped,
        /// <summary>
        ///
        /// </summary>
        DeployHookDeleted,
        /// <summary>
        ///
        /// </summary>
        DeployHookProcessed,
        /// <summary>
        ///
        /// </summary>
        Deployment,
        /// <summary>
        ///
        /// </summary>
        DeploymentCheckCreated,
        /// <summary>
        ///
        /// </summary>
        DeploymentCheckDeleted,
        /// <summary>
        ///
        /// </summary>
        DeploymentCheckUpdated,
        /// <summary>
        ///
        /// </summary>
        DeploymentChown,
        /// <summary>
        ///
        /// </summary>
        DeploymentCreationBlocked,
        /// <summary>
        ///
        /// </summary>
        DeploymentDelete,
        /// <summary>
        ///
        /// </summary>
        DeploymentPolicyBlocked,
        /// <summary>
        ///
        /// </summary>
        DeploymentProtectionAccessRequests,
        /// <summary>
        ///
        /// </summary>
        DeploymentUndeleted,
        /// <summary>
        ///
        /// </summary>
        DisabledIntegrationInstallationRemoved,
        /// <summary>
        ///
        /// </summary>
        DisconnectBitbucketApp,
        /// <summary>
        ///
        /// </summary>
        DisconnectEntire,
        /// <summary>
        ///
        /// </summary>
        DisconnectEntireInstallation,
        /// <summary>
        ///
        /// </summary>
        DisconnectGithub,
        /// <summary>
        ///
        /// </summary>
        DisconnectGithubCustomHost,
        /// <summary>
        ///
        /// </summary>
        DisconnectGithubLimited,
        /// <summary>
        ///
        /// </summary>
        DisconnectGitlabApp,
        /// <summary>
        ///
        /// </summary>
        DnsAdd,
        /// <summary>
        ///
        /// </summary>
        DnsDelete,
        /// <summary>
        ///
        /// </summary>
        DnsRecordInternal,
        /// <summary>
        ///
        /// </summary>
        DnsUpdate,
        /// <summary>
        ///
        /// </summary>
        DnsZonefileImport,
        /// <summary>
        ///
        /// </summary>
        Domain,
        /// <summary>
        ///
        /// </summary>
        DomainBuy,
        /// <summary>
        ///
        /// </summary>
        DomainCdn,
        /// <summary>
        ///
        /// </summary>
        DomainChown,
        /// <summary>
        ///
        /// </summary>
        DomainCustomNsChange,
        /// <summary>
        ///
        /// </summary>
        DomainDelegated,
        /// <summary>
        ///
        /// </summary>
        DomainDelete,
        /// <summary>
        ///
        /// </summary>
        DomainEchChange,
        /// <summary>
        ///
        /// </summary>
        DomainMoveIn,
        /// <summary>
        ///
        /// </summary>
        DomainMoveOut,
        /// <summary>
        ///
        /// </summary>
        DomainMoveOutRequestSent,
        /// <summary>
        ///
        /// </summary>
        DomainRenewChange,
        /// <summary>
        ///
        /// </summary>
        DomainServiceTypeUpdated,
        /// <summary>
        ///
        /// </summary>
        DomainTransferIn,
        /// <summary>
        ///
        /// </summary>
        DomainTransferInCanceled,
        /// <summary>
        ///
        /// </summary>
        DomainTransferInCompleted,
        /// <summary>
        ///
        /// </summary>
        DomainZoneChange,
        /// <summary>
        ///
        /// </summary>
        DomainZoneChangeInternal,
        /// <summary>
        ///
        /// </summary>
        DrainCreated,
        /// <summary>
        ///
        /// </summary>
        DrainDeleted,
        /// <summary>
        ///
        /// </summary>
        DrainDisabled,
        /// <summary>
        ///
        /// </summary>
        DrainEnabled,
        /// <summary>
        ///
        /// </summary>
        DrainUpdated,
        /// <summary>
        ///
        /// </summary>
        DriveCreated,
        /// <summary>
        ///
        /// </summary>
        DriveDeleted,
        /// <summary>
        ///
        /// </summary>
        DriveSnapshotCreated,
        /// <summary>
        ///
        /// </summary>
        DriveSnapshotDeleted,
        /// <summary>
        ///
        /// </summary>
        EdgeCacheDangerouslyDeleteBySrcImages,
        /// <summary>
        ///
        /// </summary>
        EdgeCacheDangerouslyDeleteByTags,
        /// <summary>
        ///
        /// </summary>
        EdgeCacheDangerouslyDeleteImmutableStatic,
        /// <summary>
        ///
        /// </summary>
        EdgeCacheInvalidateBySrcImages,
        /// <summary>
        ///
        /// </summary>
        EdgeCacheInvalidateByTags,
        /// <summary>
        ///
        /// </summary>
        EdgeCachePurgeAll,
        /// <summary>
        ///
        /// </summary>
        EdgeCacheRollbackPurge,
        /// <summary>
        ///
        /// </summary>
        EdgeConfigBackupRestored,
        /// <summary>
        ///
        /// </summary>
        EdgeConfigCreated,
        /// <summary>
        ///
        /// </summary>
        EdgeConfigDeleted,
        /// <summary>
        ///
        /// </summary>
        EdgeConfigItemsUpdated,
        /// <summary>
        ///
        /// </summary>
        EdgeConfigSchemaDeleted,
        /// <summary>
        ///
        /// </summary>
        EdgeConfigSchemaUpdated,
        /// <summary>
        ///
        /// </summary>
        EdgeConfigTokenCreated,
        /// <summary>
        ///
        /// </summary>
        EdgeConfigTokenDeleted,
        /// <summary>
        ///
        /// </summary>
        EdgeConfigTransferIn,
        /// <summary>
        ///
        /// </summary>
        EdgeConfigTransferOut,
        /// <summary>
        ///
        /// </summary>
        EdgeConfigUpdated,
        /// <summary>
        ///
        /// </summary>
        Email,
        /// <summary>
        ///
        /// </summary>
        EmailNotificationRuleRemoved,
        /// <summary>
        ///
        /// </summary>
        EmailNotificationRuleUpdated,
        /// <summary>
        ///
        /// </summary>
        EmuMemberRemovedUnverifiedDomain,
        /// <summary>
        ///
        /// </summary>
        EnforceDisjunctiveProductionSecrets,
        /// <summary>
        ///
        /// </summary>
        EnforceSensitiveEnvironmentVariables,
        /// <summary>
        ///
        /// </summary>
        EnvVariableAdd,
        /// <summary>
        ///
        /// </summary>
        EnvVariableDelete,
        /// <summary>
        ///
        /// </summary>
        EnvVariableEdit,
        /// <summary>
        ///
        /// </summary>
        EnvVariableMasked,
        /// <summary>
        ///
        /// </summary>
        EnvVariableRead,
        /// <summary>
        ///
        /// </summary>
        EnvVariableRead_cli_dev,
        /// <summary>
        ///
        /// </summary>
        EnvVariableRead_cli_env_add,
        /// <summary>
        ///
        /// </summary>
        EnvVariableRead_cli_env_ls,
        /// <summary>
        ///
        /// </summary>
        EnvVariableRead_cli_env_pull,
        /// <summary>
        ///
        /// </summary>
        EnvVariableRead_cli_env_rm,
        /// <summary>
        ///
        /// </summary>
        EnvVariableRead_cli_pull,
        /// <summary>
        ///
        /// </summary>
        EnvVariableRead_unknownSource,
        /// <summary>
        ///
        /// </summary>
        EnvVariableRead_v0_env_pull,
        /// <summary>
        ///
        /// </summary>
        EnvVariableRotated,
        /// <summary>
        ///
        /// </summary>
        ExperimentCreated,
        /// <summary>
        ///
        /// </summary>
        ExperimentDeleted,
        /// <summary>
        ///
        /// </summary>
        ExperimentTransitioned,
        /// <summary>
        ///
        /// </summary>
        ExperimentUpdated,
        /// <summary>
        ///
        /// </summary>
        FirewallBypassCreated,
        /// <summary>
        ///
        /// </summary>
        FirewallBypassDeleted,
        /// <summary>
        ///
        /// </summary>
        FirewallConditionalBypassCreated,
        /// <summary>
        ///
        /// </summary>
        FirewallConditionalBypassDeleted,
        /// <summary>
        ///
        /// </summary>
        FirewallConditionalBypassUpdated,
        /// <summary>
        ///
        /// </summary>
        FirewallConfigModified,
        /// <summary>
        ///
        /// </summary>
        FirewallConfigPromoted,
        /// <summary>
        ///
        /// </summary>
        FirewallConfigRemoved,
        /// <summary>
        ///
        /// </summary>
        FirewallManagedRulegroupUpdated,
        /// <summary>
        ///
        /// </summary>
        FirewallManagedRulesetUpdated,
        /// <summary>
        ///
        /// </summary>
        Flag,
        /// <summary>
        ///
        /// </summary>
        FlagArchived,
        /// <summary>
        ///
        /// </summary>
        FlagCreated,
        /// <summary>
        ///
        /// </summary>
        FlagDeleted,
        /// <summary>
        ///
        /// </summary>
        FlagUnarchived,
        /// <summary>
        ///
        /// </summary>
        FlagUpdated,
        /// <summary>
        ///
        /// </summary>
        FlagsConnectionCreated,
        /// <summary>
        ///
        /// </summary>
        FlagsConnectionDeleted,
        /// <summary>
        ///
        /// </summary>
        FlagsExplorerSubscription,
        /// <summary>
        ///
        /// </summary>
        FlagsLayerCreated,
        /// <summary>
        ///
        /// </summary>
        FlagsLayerDeleted,
        /// <summary>
        ///
        /// </summary>
        FlagsLayerUpdated,
        /// <summary>
        ///
        /// </summary>
        FlagsOverridesSigned,
        /// <summary>
        ///
        /// </summary>
        FlagsSdkKey,
        /// <summary>
        ///
        /// </summary>
        FlagsSdkKeyAdded,
        /// <summary>
        ///
        /// </summary>
        FlagsSdkKeyDeleted,
        /// <summary>
        ///
        /// </summary>
        FlagsSdkKeyRead,
        /// <summary>
        ///
        /// </summary>
        FlagsSegment,
        /// <summary>
        ///
        /// </summary>
        FlagsSettings,
        /// <summary>
        ///
        /// </summary>
        FlagsTransferred,
        /// <summary>
        ///
        /// </summary>
        FlatRateCdnAutoUpgradeConsent,
        /// <summary>
        ///
        /// </summary>
        FlatRateCdnMigrationOptOut,
        /// <summary>
        ///
        /// </summary>
        GitIntegrationRepoPush,
        /// <summary>
        ///
        /// </summary>
        GitRepositoryClaimUpdated,
        /// <summary>
        ///
        /// </summary>
        GitAccountIntegrationLinkAdded,
        /// <summary>
        ///
        /// </summary>
        GlobalConfigBackupRestored,
        /// <summary>
        ///
        /// </summary>
        GlobalConfigCreated,
        /// <summary>
        ///
        /// </summary>
        GlobalConfigDeleted,
        /// <summary>
        ///
        /// </summary>
        GlobalConfigItemsUpdated,
        /// <summary>
        ///
        /// </summary>
        GlobalConfigSchemaDeleted,
        /// <summary>
        ///
        /// </summary>
        GlobalConfigSchemaUpdated,
        /// <summary>
        ///
        /// </summary>
        GlobalConfigTokenCreated,
        /// <summary>
        ///
        /// </summary>
        GlobalConfigTokenDeleted,
        /// <summary>
        ///
        /// </summary>
        GlobalConfigTransferIn,
        /// <summary>
        ///
        /// </summary>
        GlobalConfigTransferOut,
        /// <summary>
        ///
        /// </summary>
        GlobalConfigUpdated,
        /// <summary>
        ///
        /// </summary>
        InstantRollbackCreated,
        /// <summary>
        ///
        /// </summary>
        IntegrationAccessTokenSettingsUpdated,
        /// <summary>
        ///
        /// </summary>
        IntegrationConfigurationCredentialRevoked,
        /// <summary>
        ///
        /// </summary>
        IntegrationConfigurationCredentialRotated,
        /// <summary>
        ///
        /// </summary>
        IntegrationConfigurationOwnerChanged,
        /// <summary>
        ///
        /// </summary>
        IntegrationConfigurationScopeChangeConfirmed,
        /// <summary>
        ///
        /// </summary>
        IntegrationConfigurationTransferInSuccess,
        /// <summary>
        ///
        /// </summary>
        IntegrationConfigurationTransferOutSuccess,
        /// <summary>
        ///
        /// </summary>
        IntegrationConfigurationsDisabled,
        /// <summary>
        ///
        /// </summary>
        IntegrationInstallationBillingPlanUpdated,
        /// <summary>
        ///
        /// </summary>
        IntegrationInstallationCompleted,
        /// <summary>
        ///
        /// </summary>
        IntegrationInstallationPermissionUpdated,
        /// <summary>
        ///
        /// </summary>
        IntegrationInstallationRemoved,
        /// <summary>
        ///
        /// </summary>
        IntegrationPreviousSecretRevoked,
        /// <summary>
        ///
        /// </summary>
        IntegrationResourceRedisCommandExecuted,
        /// <summary>
        ///
        /// </summary>
        IntegrationResourceSqlQueryExecuted,
        /// <summary>
        ///
        /// </summary>
        IntegrationResourceTokenMinted,
        /// <summary>
        ///
        /// </summary>
        IntegrationResourceTokenRotationPolicyUpdated,
        /// <summary>
        ///
        /// </summary>
        IntegrationResourceTokenSigningKeyActivated,
        /// <summary>
        ///
        /// </summary>
        IntegrationResourceTokenSigningKeyRotated,
        /// <summary>
        ///
        /// </summary>
        IntegrationScopeChanged,
        /// <summary>
        ///
        /// </summary>
        IntegrationSecretRotated,
        /// <summary>
        ///
        /// </summary>
        InvoiceModified,
        /// <summary>
        ///
        /// </summary>
        InvoiceRefunded,
        /// <summary>
        ///
        /// </summary>
        InvoiceReissued,
        /// <summary>
        ///
        /// </summary>
        KmsIssuerCreated,
        /// <summary>
        ///
        /// </summary>
        KmsIssuerDeleted,
        /// <summary>
        ///
        /// </summary>
        KmsIssuerKeyActivated,
        /// <summary>
        ///
        /// </summary>
        KmsIssuerKeyCreated,
        /// <summary>
        ///
        /// </summary>
        KmsIssuerKeyRevoked,
        /// <summary>
        ///
        /// </summary>
        KmsIssuerKeyRotated,
        /// <summary>
        ///
        /// </summary>
        KmsIssuerPolicyCreated,
        /// <summary>
        ///
        /// </summary>
        KmsIssuerPolicyDeleted,
        /// <summary>
        ///
        /// </summary>
        KmsIssuerPolicyUpdated,
        /// <summary>
        ///
        /// </summary>
        KmsIssuerUpdated,
        /// <summary>
        ///
        /// </summary>
        LogDrainCreated,
        /// <summary>
        ///
        /// </summary>
        LogDrainDeleted,
        /// <summary>
        ///
        /// </summary>
        LogDrainDisabled,
        /// <summary>
        ///
        /// </summary>
        LogDrainEnabled,
        /// <summary>
        ///
        /// </summary>
        Login,
        /// <summary>
        ///
        /// </summary>
        LoginConnectionLinked,
        /// <summary>
        ///
        /// </summary>
        LoginConnectionUnlinked,
        /// <summary>
        ///
        /// </summary>
        ManagedProjectConfigUpdated,
        /// <summary>
        ///
        /// </summary>
        ManagedProjectRequestTokenCreated,
        /// <summary>
        ///
        /// </summary>
        ManualDeploymentPromotionCreated,
        /// <summary>
        ///
        /// </summary>
        MarketplaceAutoCardCollectionUpdated,
        /// <summary>
        ///
        /// </summary>
        MarketplaceBillingCollectionUpdated,
        /// <summary>
        ///
        /// </summary>
        MarketplaceFlexCommitOptIn,
        /// <summary>
        ///
        /// </summary>
        MarketplaceIntegrationAllowlistUpdated,
        /// <summary>
        ///
        /// </summary>
        MessageboardChannelCreated,
        /// <summary>
        ///
        /// </summary>
        MessageboardChannelUpdated,
        /// <summary>
        ///
        /// </summary>
        MessageboardCreated,
        /// <summary>
        ///
        /// </summary>
        MessageboardDeleted,
        /// <summary>
        ///
        /// </summary>
        MessageboardGrantCreated,
        /// <summary>
        ///
        /// </summary>
        MessageboardGrantRevoked,
        /// <summary>
        ///
        /// </summary>
        MessageboardGrantUpdated,
        /// <summary>
        ///
        /// </summary>
        MessageboardPrivateChannelCreated,
        /// <summary>
        ///
        /// </summary>
        MessageboardPrivateChannelUpdated,
        /// <summary>
        ///
        /// </summary>
        MessageboardPrivateCreated,
        /// <summary>
        ///
        /// </summary>
        MessageboardPrivateDeleted,
        /// <summary>
        ///
        /// </summary>
        MessageboardPrivateGrantCreated,
        /// <summary>
        ///
        /// </summary>
        MessageboardPrivateGrantRevoked,
        /// <summary>
        ///
        /// </summary>
        MessageboardPrivateGrantUpdated,
        /// <summary>
        ///
        /// </summary>
        MessageboardPrivateProjectGranted,
        /// <summary>
        ///
        /// </summary>
        MessageboardPrivateProjectRevoked,
        /// <summary>
        ///
        /// </summary>
        MessageboardPrivateRestored,
        /// <summary>
        ///
        /// </summary>
        MessageboardPrivateSyncCreated,
        /// <summary>
        ///
        /// </summary>
        MessageboardPrivateSyncRemoved,
        /// <summary>
        ///
        /// </summary>
        MessageboardPrivateUpdated,
        /// <summary>
        ///
        /// </summary>
        MessageboardProjectChannelCreated,
        /// <summary>
        ///
        /// </summary>
        MessageboardProjectCreated,
        /// <summary>
        ///
        /// </summary>
        MessageboardProjectGranted,
        /// <summary>
        ///
        /// </summary>
        MessageboardProjectPrivateChannelCreated,
        /// <summary>
        ///
        /// </summary>
        MessageboardProjectRevoked,
        /// <summary>
        ///
        /// </summary>
        MessageboardRestored,
        /// <summary>
        ///
        /// </summary>
        MessageboardSchemaRegistered,
        /// <summary>
        ///
        /// </summary>
        MessageboardSyncCreated,
        /// <summary>
        ///
        /// </summary>
        MessageboardSyncRemoved,
        /// <summary>
        ///
        /// </summary>
        MessageboardUpdated,
        /// <summary>
        ///
        /// </summary>
        MessageboardVisibilityUpdated,
        /// <summary>
        ///
        /// </summary>
        MicrofrontendGroupAdded,
        /// <summary>
        ///
        /// </summary>
        MicrofrontendGroupDeleted,
        /// <summary>
        ///
        /// </summary>
        MicrofrontendGroupUpdated,
        /// <summary>
        ///
        /// </summary>
        MicrofrontendProjectAddedToGroup,
        /// <summary>
        ///
        /// </summary>
        MicrofrontendProjectRemovedFromGroup,
        /// <summary>
        ///
        /// </summary>
        MicrofrontendProjectUpdated,
        /// <summary>
        ///
        /// </summary>
        MonitoringAlertUpdated,
        /// <summary>
        ///
        /// </summary>
        MonitoringDisabled,
        /// <summary>
        ///
        /// </summary>
        MonitoringEnabled,
        /// <summary>
        ///
        /// </summary>
        OauthAppConnectionCreated,
        /// <summary>
        ///
        /// </summary>
        OauthAppConnectionRemoved,
        /// <summary>
        ///
        /// </summary>
        OauthAppConnectionUpdated,
        /// <summary>
        ///
        /// </summary>
        OauthAppCreated,
        /// <summary>
        ///
        /// </summary>
        OauthAppDeleted,
        /// <summary>
        ///
        /// </summary>
        OauthAppSecretDeleted,
        /// <summary>
        ///
        /// </summary>
        OauthAppSecretGenerated,
        /// <summary>
        ///
        /// </summary>
        OauthAppTokenCreated,
        /// <summary>
        ///
        /// </summary>
        OauthAppUpdated,
        /// <summary>
        ///
        /// </summary>
        ObservabilityDisabled,
        /// <summary>
        ///
        /// </summary>
        ObservabilityEnabled,
        /// <summary>
        ///
        /// </summary>
        ObservabilityPlusProjectDisabled,
        /// <summary>
        ///
        /// </summary>
        ObservabilityPlusProjectEnabled,
        /// <summary>
        ///
        /// </summary>
        OidcPolicyCreated,
        /// <summary>
        ///
        /// </summary>
        OidcPolicyDeleted,
        /// <summary>
        ///
        /// </summary>
        OidcPolicyUpdated,
        /// <summary>
        ///
        /// </summary>
        OidcPolicyUsedToObtainAppToken,
        /// <summary>
        ///
        /// </summary>
        OrgFirewallConfigModified,
        /// <summary>
        ///
        /// </summary>
        OrgFirewallConfigPromoted,
        /// <summary>
        ///
        /// </summary>
        OrganizationAdminGrant,
        /// <summary>
        ///
        /// </summary>
        OrganizationAdminInviteRevoked,
        /// <summary>
        ///
        /// </summary>
        OrganizationAdminRemoved,
        /// <summary>
        ///
        /// </summary>
        OrganizationAvatarUpdate,
        /// <summary>
        ///
        /// </summary>
        OrganizationCreate,
        /// <summary>
        ///
        /// </summary>
        OrganizationDelete,
        /// <summary>
        ///
        /// </summary>
        OrganizationDomainVerificationCreated,
        /// <summary>
        ///
        /// </summary>
        OrganizationDomainVerificationDeleted,
        /// <summary>
        ///
        /// </summary>
        OrganizationDomainVerificationVerified,
        /// <summary>
        ///
        /// </summary>
        OrganizationDsyncActivate,
        /// <summary>
        ///
        /// </summary>
        OrganizationDsyncDelete,
        /// <summary>
        ///
        /// </summary>
        OrganizationDsyncGroupDelete,
        /// <summary>
        ///
        /// </summary>
        OrganizationDsyncGroupUpsert,
        /// <summary>
        ///
        /// </summary>
        OrganizationDsyncSyncStart,
        /// <summary>
        ///
        /// </summary>
        OrganizationEmuDomainsMerged,
        /// <summary>
        ///
        /// </summary>
        OrganizationEmuTeamUpdated,
        /// <summary>
        ///
        /// </summary>
        OrganizationEmuUpdated,
        /// <summary>
        ///
        /// </summary>
        OrganizationMfaUpdated,
        /// <summary>
        ///
        /// </summary>
        OrganizationNameUpdate,
        /// <summary>
        ///
        /// </summary>
        OrganizationSlugUpdate,
        /// <summary>
        ///
        /// </summary>
        OrganizationSsoAdopted,
        /// <summary>
        ///
        /// </summary>
        OrganizationSsoDeleted,
        /// <summary>
        ///
        /// </summary>
        OrganizationSsoEnforced,
        /// <summary>
        ///
        /// </summary>
        OrganizationSsoNewTeamsUpdate,
        /// <summary>
        ///
        /// </summary>
        OrganizationTeamAdd,
        /// <summary>
        ///
        /// </summary>
        OrganizationTeamCreate,
        /// <summary>
        ///
        /// </summary>
        OrganizationTeamDelete,
        /// <summary>
        ///
        /// </summary>
        OrganizationTeamDsyncUpdate,
        /// <summary>
        ///
        /// </summary>
        OrganizationTeamSsoUpdate,
        /// <summary>
        ///
        /// </summary>
        OrganizationUpdateAccountFlowDismissed,
        /// <summary>
        ///
        /// </summary>
        OrganizationUpdateAccountFlowTriggered,
        /// <summary>
        ///
        /// </summary>
        OwnerBlocked,
        /// <summary>
        ///
        /// </summary>
        OwnerSoftBlocked,
        /// <summary>
        ///
        /// </summary>
        OwnerSoftUnblocked,
        /// <summary>
        ///
        /// </summary>
        OwnerUnblocked,
        /// <summary>
        ///
        /// </summary>
        PageIntegrityConfigUpdated,
        /// <summary>
        ///
        /// </summary>
        PageIntegrityHeaderApproved,
        /// <summary>
        ///
        /// </summary>
        PageIntegrityHeaderRejected,
        /// <summary>
        ///
        /// </summary>
        PageIntegrityInventoryCleared,
        /// <summary>
        ///
        /// </summary>
        PageIntegrityResourceApproved,
        /// <summary>
        ///
        /// </summary>
        PageIntegrityResourceDeleted,
        /// <summary>
        ///
        /// </summary>
        PageIntegrityResourceRejected,
        /// <summary>
        ///
        /// </summary>
        PageIntegrityScriptApprovalRuleCreated,
        /// <summary>
        ///
        /// </summary>
        PageIntegrityScriptApprovalRuleDeleted,
        /// <summary>
        ///
        /// </summary>
        PasskeyCreated,
        /// <summary>
        ///
        /// </summary>
        PasskeyDeleted,
        /// <summary>
        ///
        /// </summary>
        PasskeyUpdated,
        /// <summary>
        ///
        /// </summary>
        PassportAccessGranted,
        /// <summary>
        ///
        /// </summary>
        PasswordProtectionDisabled,
        /// <summary>
        ///
        /// </summary>
        PasswordProtectionEnabled,
        /// <summary>
        ///
        /// </summary>
        PaymentMethodAdded,
        /// <summary>
        ///
        /// </summary>
        PaymentMethodDefaultUpdated,
        /// <summary>
        ///
        /// </summary>
        PaymentMethodRemoved,
        /// <summary>
        ///
        /// </summary>
        PerimeterCreated,
        /// <summary>
        ///
        /// </summary>
        PerimeterDeleted,
        /// <summary>
        ///
        /// </summary>
        PerimeterRenamed,
        /// <summary>
        ///
        /// </summary>
        PerimeterRolledBack,
        /// <summary>
        ///
        /// </summary>
        PerimeterUpdated,
        /// <summary>
        ///
        /// </summary>
        Plan,
        /// <summary>
        ///
        /// </summary>
        PlanCancelationScheduled,
        /// <summary>
        ///
        /// </summary>
        PlanCancelationUnscheduled,
        /// <summary>
        ///
        /// </summary>
        PreviewDeploymentSuffixDisabled,
        /// <summary>
        ///
        /// </summary>
        PreviewDeploymentSuffixEnabled,
        /// <summary>
        ///
        /// </summary>
        PreviewDeploymentSuffixUpdate,
        /// <summary>
        ///
        /// </summary>
        PrivatelinkEndpointCreated,
        /// <summary>
        ///
        /// </summary>
        PrivatelinkEndpointDeleted,
        /// <summary>
        ///
        /// </summary>
        PrivatelinkEndpointReconciled,
        /// <summary>
        ///
        /// </summary>
        PrivatelinkEndpointUpdated,
        /// <summary>
        ///
        /// </summary>
        ProductPaused,
        /// <summary>
        ///
        /// </summary>
        ProductResumed,
        /// <summary>
        ///
        /// </summary>
        ProductionBranchUpdated,
        /// <summary>
        ///
        /// </summary>
        ProjectAddAlias,
        /// <summary>
        ///
        /// </summary>
        ProjectAddRedirect,
        /// <summary>
        ///
        /// </summary>
        ProjectAffectedProjectsDeploymentsUpdated,
        /// <summary>
        ///
        /// </summary>
        ProjectAliasConfiguredChange,
        /// <summary>
        ///
        /// </summary>
        ProjectAnalyticsDisabled,
        /// <summary>
        ///
        /// </summary>
        ProjectAnalyticsEnabled,
        /// <summary>
        ///
        /// </summary>
        ProjectAutoAssignCustomProductionDomainsUpdated,
        /// <summary>
        ///
        /// </summary>
        ProjectAutomationBypass,
        /// <summary>
        ///
        /// </summary>
        ProjectAvatarDarkModeUpdate,
        /// <summary>
        ///
        /// </summary>
        ProjectAvatarUpdate,
        /// <summary>
        ///
        /// </summary>
        ProjectBuildCommandUpdated,
        /// <summary>
        ///
        /// </summary>
        ProjectBuildLogsAndSourceProtectionUpdated,
        /// <summary>
        ///
        /// </summary>
        ProjectBuildMachineArchitectureUpdated,
        /// <summary>
        ///
        /// </summary>
        ProjectBuildMachineUpdated,
        /// <summary>
        ///
        /// </summary>
        ProjectCardWidgetPreferenceUpdated,
        /// <summary>
        ///
        /// </summary>
        ProjectClientCertDelete,
        /// <summary>
        ///
        /// </summary>
        ProjectClientCertUpload,
        /// <summary>
        ///
        /// </summary>
        ProjectConnectConfigurations,
        /// <summary>
        ///
        /// </summary>
        ProjectConsolidatedGitCommitStatusUpdated,
        /// <summary>
        ///
        /// </summary>
        ProjectCreated,
        /// <summary>
        ///
        /// </summary>
        ProjectCronJobsToggled,
        /// <summary>
        ///
        /// </summary>
        ProjectCustomEnvironmentCreated,
        /// <summary>
        ///
        /// </summary>
        ProjectCustomEnvironmentDeleted,
        /// <summary>
        ///
        /// </summary>
        ProjectCustomEnvironmentSchedulesDefaultUpdated,
        /// <summary>
        ///
        /// </summary>
        ProjectCustomEnvironmentUpdated,
        /// <summary>
        ///
        /// </summary>
        ProjectCustomerSuccessCodeVisibilityUpdated,
        /// <summary>
        ///
        /// </summary>
        ProjectDelete,
        /// <summary>
        ///
        /// </summary>
        ProjectDeploymentPolicyUpdated,
        /// <summary>
        ///
        /// </summary>
        ProjectDeploymentRetentionUpdated,
        /// <summary>
        ///
        /// </summary>
        ProjectDirectoryListing,
        /// <summary>
        ///
        /// </summary>
        ProjectDomainDeleted,
        /// <summary>
        ///
        /// </summary>
        ProjectDomainMoved,
        /// <summary>
        ///
        /// </summary>
        ProjectDomainUnverified,
        /// <summary>
        ///
        /// </summary>
        ProjectDomainUpdated,
        /// <summary>
        ///
        /// </summary>
        ProjectDomainVerified,
        /// <summary>
        ///
        /// </summary>
        ProjectElasticConcurrencyUpdated,
        /// <summary>
        ///
        /// </summary>
        ProjectExpirationLocked,
        /// <summary>
        ///
        /// </summary>
        ProjectExpirationReached,
        /// <summary>
        ///
        /// </summary>
        ProjectExpirationRemoved,
        /// <summary>
        ///
        /// </summary>
        ProjectExpirationScheduled,
        /// <summary>
        ///
        /// </summary>
        ProjectExpirationUnlocked,
        /// <summary>
        ///
        /// </summary>
        ProjectExternalRewriteCachingUpdated,
        /// <summary>
        ///
        /// </summary>
        ProjectFrameworkUpdated,
        /// <summary>
        ///
        /// </summary>
        ProjectFunctionCpuMemory,
        /// <summary>
        ///
        /// </summary>
        ProjectFunctionFailover,
        /// <summary>
        ///
        /// </summary>
        ProjectFunctionMaxDuration,
        /// <summary>
        ///
        /// </summary>
        ProjectFunctionRegions,
        /// <summary>
        ///
        /// </summary>
        ProjectFunctionsBetaUpdated,
        /// <summary>
        ///
        /// </summary>
        ProjectFunctionsFluidDisabled,
        /// <summary>
        ///
        /// </summary>
        ProjectFunctionsFluidEnabled,
        /// <summary>
        ///
        /// </summary>
        ProjectGitCommitCommentsToggled,
        /// <summary>
        ///
        /// </summary>
        ProjectGitCommitStatusToggled,
        /// <summary>
        ///
        /// </summary>
        ProjectGitCreateDeploymentsToggled,
        /// <summary>
        ///
        /// </summary>
        ProjectGitCredentialAttestationCreated,
        /// <summary>
        ///
        /// </summary>
        ProjectGitCredentialAttestationDeleted,
        /// <summary>
        ///
        /// </summary>
        ProjectGitCredentialBoundCreated,
        /// <summary>
        ///
        /// </summary>
        ProjectGitCredentialBoundDeleted,
        /// <summary>
        ///
        /// </summary>
        ProjectGitCredentialBoundUpdated,
        /// <summary>
        ///
        /// </summary>
        ProjectGitCredentialGrantAttestationRevoked,
        /// <summary>
        ///
        /// </summary>
        ProjectGitCredentialGrantAttested,
        /// <summary>
        ///
        /// </summary>
        ProjectGitCredentialGrantCreated,
        /// <summary>
        ///
        /// </summary>
        ProjectGitCredentialGrantDeleted,
        /// <summary>
        ///
        /// </summary>
        ProjectGitCredentialGrantUpdated,
        /// <summary>
        ///
        /// </summary>
        ProjectGitCredentialTokenMinted,
        /// <summary>
        ///
        /// </summary>
        ProjectGitForkProtectionUpdated,
        /// <summary>
        ///
        /// </summary>
        ProjectGitLfsToggled,
        /// <summary>
        ///
        /// </summary>
        ProjectGitPrCommentsToggled,
        /// <summary>
        ///
        /// </summary>
        ProjectGitRepositoryConnected,
        /// <summary>
        ///
        /// </summary>
        ProjectGitRepositoryDisconnected,
        /// <summary>
        ///
        /// </summary>
        ProjectGitRepositoryDispatchEventsToggled,
        /// <summary>
        ///
        /// </summary>
        ProjectGitRequireVerifiedCommitsToggled,
        /// <summary>
        ///
        /// </summary>
        ProjectIgnoredBuildStepUpdated,
        /// <summary>
        ///
        /// </summary>
        ProjectInstallCommandUpdated,
        /// <summary>
        ///
        /// </summary>
        ProjectMemberAdded,
        /// <summary>
        ///
        /// </summary>
        ProjectMemberInvited,
        /// <summary>
        ///
        /// </summary>
        ProjectMemberRemoved,
        /// <summary>
        ///
        /// </summary>
        ProjectMemberRemovedBatch,
        /// <summary>
        ///
        /// </summary>
        ProjectMemberUpdated,
        /// <summary>
        ///
        /// </summary>
        ProjectMoveInSuccess,
        /// <summary>
        ///
        /// </summary>
        ProjectMoveOutFailed,
        /// <summary>
        ///
        /// </summary>
        ProjectMoveOutStarted,
        /// <summary>
        ///
        /// </summary>
        ProjectMoveOutSuccess,
        /// <summary>
        ///
        /// </summary>
        ProjectName,
        /// <summary>
        ///
        /// </summary>
        ProjectNodeVersionUpdated,
        /// <summary>
        ///
        /// </summary>
        ProjectOidcIssuerModeUpdated,
        /// <summary>
        ///
        /// </summary>
        ProjectOidcTokenCreated,
        /// <summary>
        ///
        /// </summary>
        ProjectOptionsAllowlist,
        /// <summary>
        ///
        /// </summary>
        ProjectOutputDirectoryUpdated,
        /// <summary>
        ///
        /// </summary>
        ProjectPassportUpdated,
        /// <summary>
        ///
        /// </summary>
        ProjectPasswordProtection,
        /// <summary>
        ///
        /// </summary>
        ProjectPaused,
        /// <summary>
        ///
        /// </summary>
        ProjectPerimetersUpdated,
        /// <summary>
        ///
        /// </summary>
        ProjectPreviewDeploymentSuffix,
        /// <summary>
        ///
        /// </summary>
        ProjectPreviewEnvironmentBranchTrackingUpdated,
        /// <summary>
        ///
        /// </summary>
        ProjectPrioritizeProductionBuildsUpdated,
        /// <summary>
        ///
        /// </summary>
        ProjectProgramEnrollmentChanged,
        /// <summary>
        ///
        /// </summary>
        ProjectProtectedSourcemapsUpdated,
        /// <summary>
        ///
        /// </summary>
        ProjectRemoveVercelRequestHeadersUpdated,
        /// <summary>
        ///
        /// </summary>
        ProjectRollbackDescriptionUpdated,
        /// <summary>
        ///
        /// </summary>
        ProjectRollingReleaseAborted,
        /// <summary>
        ///
        /// </summary>
        ProjectRollingReleaseApproved,
        /// <summary>
        ///
        /// </summary>
        ProjectRollingReleaseCompleted,
        /// <summary>
        ///
        /// </summary>
        ProjectRollingReleaseConfigured,
        /// <summary>
        ///
        /// </summary>
        ProjectRollingReleaseContinued,
        /// <summary>
        ///
        /// </summary>
        ProjectRollingReleaseDisabled,
        /// <summary>
        ///
        /// </summary>
        ProjectRollingReleaseEnabled,
        /// <summary>
        ///
        /// </summary>
        ProjectRollingReleasePaused,
        /// <summary>
        ///
        /// </summary>
        ProjectRollingReleaseStarted,
        /// <summary>
        ///
        /// </summary>
        ProjectRollingReleaseTimer,
        /// <summary>
        ///
        /// </summary>
        ProjectRootDirectoryUpdated,
        /// <summary>
        ///
        /// </summary>
        ProjectRoutesVersionPromoted,
        /// <summary>
        ///
        /// </summary>
        ProjectRoutesVersionRestored,
        /// <summary>
        ///
        /// </summary>
        ProjectSandboxConfigUpdated,
        /// <summary>
        ///
        /// </summary>
        ProjectSandboxUrlProtectionUpdated,
        /// <summary>
        ///
        /// </summary>
        ProjectSkewProtectionAllowedDomainsUpdated,
        /// <summary>
        ///
        /// </summary>
        ProjectSkewProtectionMaxAgeUpdated,
        /// <summary>
        ///
        /// </summary>
        ProjectSkewProtectionThresholdUpdated,
        /// <summary>
        ///
        /// </summary>
        ProjectSourceFilesOutsideRootDirectoryUpdated,
        /// <summary>
        ///
        /// </summary>
        ProjectSpeedInsightsDisabled,
        /// <summary>
        ///
        /// </summary>
        ProjectSpeedInsightsEnabled,
        /// <summary>
        ///
        /// </summary>
        ProjectSpeedInsightsFreeDataStarted,
        /// <summary>
        ///
        /// </summary>
        ProjectSsoProtection,
        /// <summary>
        ///
        /// </summary>
        ProjectStaticIpsUpdated,
        /// <summary>
        ///
        /// </summary>
        ProjectTransferRequestAccepted,
        /// <summary>
        ///
        /// </summary>
        ProjectTransferRequestCanceled,
        /// <summary>
        ///
        /// </summary>
        ProjectTransferRequestCreated,
        /// <summary>
        ///
        /// </summary>
        ProjectTransferRequestRejected,
        /// <summary>
        ///
        /// </summary>
        ProjectTransferRequestRejectedByDestination,
        /// <summary>
        ///
        /// </summary>
        ProjectTrustedIps,
        /// <summary>
        ///
        /// </summary>
        ProjectTrustedSources,
        /// <summary>
        ///
        /// </summary>
        ProjectUnpaused,
        /// <summary>
        ///
        /// </summary>
        ProjectWebAnalyticsDisabled,
        /// <summary>
        ///
        /// </summary>
        ProjectWebAnalyticsEnabled,
        /// <summary>
        ///
        /// </summary>
        ProtectedGitScopeAdded,
        /// <summary>
        ///
        /// </summary>
        ProtectedGitScopeRemoved,
        /// <summary>
        ///
        /// </summary>
        RepositoryCiEnvVariableCreate,
        /// <summary>
        ///
        /// </summary>
        RepositoryCiEnvVariableDelete,
        /// <summary>
        ///
        /// </summary>
        RepositoryCiEnvVariableUpdate,
        /// <summary>
        ///
        /// </summary>
        RuntimeCachePurgeAll,
        /// <summary>
        ///
        /// </summary>
        SamlConnectionCreated,
        /// <summary>
        ///
        /// </summary>
        SamlConnectionDeleted,
        /// <summary>
        ///
        /// </summary>
        SamlIdpMaterialDeleted,
        /// <summary>
        ///
        /// </summary>
        SamlIdpMaterialPendingSet,
        /// <summary>
        ///
        /// </summary>
        SamlIdpMaterialSet,
        /// <summary>
        ///
        /// </summary>
        SamlIdpMaterialSystemDeleted,
        /// <summary>
        ///
        /// </summary>
        SamlIdpMaterialSystemSet,
        /// <summary>
        ///
        /// </summary>
        SamlLoginProviderChanged,
        /// <summary>
        ///
        /// </summary>
        SandboxAiGatewayCredentialsConfigured,
        /// <summary>
        ///
        /// </summary>
        SandboxAliasAssigned,
        /// <summary>
        ///
        /// </summary>
        SandboxAliasDelete,
        /// <summary>
        ///
        /// </summary>
        SandboxDriveCreated,
        /// <summary>
        ///
        /// </summary>
        SandboxDriveDeleted,
        /// <summary>
        ///
        /// </summary>
        SandboxDriveSnapshotCreated,
        /// <summary>
        ///
        /// </summary>
        SandboxDriveSnapshotDeleted,
        /// <summary>
        ///
        /// </summary>
        SandboxExpiryNotificationLeadTimeUpdated,
        /// <summary>
        ///
        /// </summary>
        SandboxNpmCredentialsConfigured,
        /// <summary>
        ///
        /// </summary>
        SandboxProcessesUpdated,
        /// <summary>
        ///
        /// </summary>
        SandboxSignedCommitIdentityConfigured,
        /// <summary>
        ///
        /// </summary>
        SandboxSnapshotRegionsUpdated,
        /// <summary>
        ///
        /// </summary>
        Scale,
        /// <summary>
        ///
        /// </summary>
        ScaleAuto,
        /// <summary>
        ///
        /// </summary>
        ScheduleCreated,
        /// <summary>
        ///
        /// </summary>
        ScheduleDeleted,
        /// <summary>
        ///
        /// </summary>
        ScheduleDisabled,
        /// <summary>
        ///
        /// </summary>
        ScheduleEnabled,
        /// <summary>
        ///
        /// </summary>
        ScheduleInvoked,
        /// <summary>
        ///
        /// </summary>
        SchedulePayloadRead,
        /// <summary>
        ///
        /// </summary>
        ScheduleUpdated,
        /// <summary>
        ///
        /// </summary>
        SecondaryEmailAdded,
        /// <summary>
        ///
        /// </summary>
        SecondaryEmailRemoved,
        /// <summary>
        ///
        /// </summary>
        SecondaryEmailVerified,
        /// <summary>
        ///
        /// </summary>
        SecretAdd,
        /// <summary>
        ///
        /// </summary>
        SecretDelete,
        /// <summary>
        ///
        /// </summary>
        SecretRename,
        /// <summary>
        ///
        /// </summary>
        SecurityListCreated,
        /// <summary>
        ///
        /// </summary>
        SecurityListDeleted,
        /// <summary>
        ///
        /// </summary>
        SecurityListUpdated,
        /// <summary>
        ///
        /// </summary>
        SecurityPlusUpdated,
        /// <summary>
        ///
        /// </summary>
        SetBio,
        /// <summary>
        ///
        /// </summary>
        SetName,
        /// <summary>
        ///
        /// </summary>
        SetProfiles,
        /// <summary>
        ///
        /// </summary>
        SetScale,
        /// <summary>
        ///
        /// </summary>
        SharedEnvVariableCreate,
        /// <summary>
        ///
        /// </summary>
        SharedEnvVariableDelete,
        /// <summary>
        ///
        /// </summary>
        SharedEnvVariableRead,
        /// <summary>
        ///
        /// </summary>
        SharedEnvVariableRepoLink,
        /// <summary>
        ///
        /// </summary>
        SharedEnvVariableRepoUnlink,
        /// <summary>
        ///
        /// </summary>
        SharedEnvVariableUpdate,
        /// <summary>
        ///
        /// </summary>
        ShowIpAddresses,
        /// <summary>
        ///
        /// </summary>
        Signup,
        /// <summary>
        ///
        /// </summary>
        SignupViaBitbucket,
        /// <summary>
        ///
        /// </summary>
        SignupViaGithub,
        /// <summary>
        ///
        /// </summary>
        SignupViaGitlab,
        /// <summary>
        ///
        /// </summary>
        SpeedInsightsSettingsUpdated,
        /// <summary>
        ///
        /// </summary>
        SpendCreated,
        /// <summary>
        ///
        /// </summary>
        SpendDeleted,
        /// <summary>
        ///
        /// </summary>
        SpendUpdated,
        /// <summary>
        ///
        /// </summary>
        SsoLogin,
        /// <summary>
        ///
        /// </summary>
        StartupTermsAccepted,
        /// <summary>
        ///
        /// </summary>
        StorageAcceptTos,
        /// <summary>
        ///
        /// </summary>
        StorageAccessTokenSet,
        /// <summary>
        ///
        /// </summary>
        StorageAccessedDataBrowser,
        /// <summary>
        ///
        /// </summary>
        StorageConnectProject,
        /// <summary>
        ///
        /// </summary>
        StorageCreate,
        /// <summary>
        ///
        /// </summary>
        StorageDelete,
        /// <summary>
        ///
        /// </summary>
        StorageDisconnectProject,
        /// <summary>
        ///
        /// </summary>
        StorageDisconnectProjects,
        /// <summary>
        ///
        /// </summary>
        StorageInactiveStoreDeleted,
        /// <summary>
        ///
        /// </summary>
        StorageResetCredentials,
        /// <summary>
        ///
        /// </summary>
        StorageResourceReplCommand,
        /// <summary>
        ///
        /// </summary>
        StorageSetLocked,
        /// <summary>
        ///
        /// </summary>
        StorageTransferInSuccess,
        /// <summary>
        ///
        /// </summary>
        StorageTransferOutSuccess,
        /// <summary>
        ///
        /// </summary>
        StorageTransferRequestCreated,
        /// <summary>
        ///
        /// </summary>
        StorageUpdate,
        /// <summary>
        ///
        /// </summary>
        StorageUpdateProjectConnection,
        /// <summary>
        ///
        /// </summary>
        StorageUpgradeProjectConnectionToOidc,
        /// <summary>
        ///
        /// </summary>
        StorageViewSecret,
        /// <summary>
        ///
        /// </summary>
        StrictConnectors,
        /// <summary>
        ///
        /// </summary>
        StrictDeploymentProtectionSettings,
        /// <summary>
        ///
        /// </summary>
        StrictPasswordProtectionSettings,
        /// <summary>
        ///
        /// </summary>
        StrictShareableLinks,
        /// <summary>
        ///
        /// </summary>
        SubscriptionCreated,
        /// <summary>
        ///
        /// </summary>
        SubscriptionProductAdded,
        /// <summary>
        ///
        /// </summary>
        SubscriptionProductRemoved,
        /// <summary>
        ///
        /// </summary>
        SubscriptionUpdated,
        /// <summary>
        ///
        /// </summary>
        SupportSessionCreated,
        /// <summary>
        ///
        /// </summary>
        Team,
        /// <summary>
        ///
        /// </summary>
        TeamAgentBillingMigrationDecisionChanged,
        /// <summary>
        ///
        /// </summary>
        TeamAvatarUpdate,
        /// <summary>
        ///
        /// </summary>
        TeamCollaborationSettingsUpdated,
        /// <summary>
        ///
        /// </summary>
        TeamDataCacheUserDisabledUpdated,
        /// <summary>
        ///
        /// </summary>
        TeamDefaultBuildMachineUpdated,
        /// <summary>
        ///
        /// </summary>
        TeamDefaultPassportUpdated,
        /// <summary>
        ///
        /// </summary>
        TeamDelete,
        /// <summary>
        ///
        /// </summary>
        TeamDeploymentPolicyUpdated,
        /// <summary>
        ///
        /// </summary>
        TeamDeploymentStorageHighRetentionOptIn,
        /// <summary>
        ///
        /// </summary>
        TeamDeploymentStorageRetentionOptOut,
        /// <summary>
        ///
        /// </summary>
        TeamDomainVerificationCreated,
        /// <summary>
        ///
        /// </summary>
        TeamDomainVerificationDeleted,
        /// <summary>
        ///
        /// </summary>
        TeamDomainVerificationVerified,
        /// <summary>
        ///
        /// </summary>
        TeamEmailDomainUpdate,
        /// <summary>
        ///
        /// </summary>
        TeamEmuUpdated,
        /// <summary>
        ///
        /// </summary>
        TeamEndedTrial,
        /// <summary>
        ///
        /// </summary>
        TeamFirewallConfigModified,
        /// <summary>
        ///
        /// </summary>
        TeamFirewallConfigPromoted,
        /// <summary>
        ///
        /// </summary>
        TeamGitRepositoryDispatchEventsToggled,
        /// <summary>
        ///
        /// </summary>
        TeamGitRequireVerifiedCommitsToggled,
        /// <summary>
        ///
        /// </summary>
        TeamInviteBulkDelete,
        /// <summary>
        ///
        /// </summary>
        TeamInviteCodeReset,
        /// <summary>
        ///
        /// </summary>
        TeamInviteLinkCreated,
        /// <summary>
        ///
        /// </summary>
        TeamInviteLinkDeleted,
        /// <summary>
        ///
        /// </summary>
        TeamIpBlockingRulesCreated,
        /// <summary>
        ///
        /// </summary>
        TeamIpBlockingRulesRemoved,
        /// <summary>
        ///
        /// </summary>
        TeamMemberAdd,
        /// <summary>
        ///
        /// </summary>
        TeamMemberConfirmRequest,
        /// <summary>
        ///
        /// </summary>
        TeamMemberDeclineRequest,
        /// <summary>
        ///
        /// </summary>
        TeamMemberDelete,
        /// <summary>
        ///
        /// </summary>
        TeamMemberEntitlementAdded,
        /// <summary>
        ///
        /// </summary>
        TeamMemberEntitlementCanceled,
        /// <summary>
        ///
        /// </summary>
        TeamMemberEntitlementReactivated,
        /// <summary>
        ///
        /// </summary>
        TeamMemberEntitlementRemoved,
        /// <summary>
        ///
        /// </summary>
        TeamMemberJoin,
        /// <summary>
        ///
        /// </summary>
        TeamMemberLeave,
        /// <summary>
        ///
        /// </summary>
        TeamMemberRequestAccess,
        /// <summary>
        ///
        /// </summary>
        TeamMemberRoleUpdate,
        /// <summary>
        ///
        /// </summary>
        TeamMemberSsoAuthorizationAttempt,
        /// <summary>
        ///
        /// </summary>
        TeamMfaEnforcementUpdated,
        /// <summary>
        ///
        /// </summary>
        TeamNameUpdate,
        /// <summary>
        ///
        /// </summary>
        TeamPaidInvoice,
        /// <summary>
        ///
        /// </summary>
        TeamProgramEnrollmentChanged,
        /// <summary>
        ///
        /// </summary>
        TeamRemoteCachingPurge,
        /// <summary>
        ///
        /// </summary>
        TeamRemoteCachingUpdate,
        /// <summary>
        ///
        /// </summary>
        TeamRuntimeCacheUpdated,
        /// <summary>
        ///
        /// </summary>
        TeamSamlEnforced,
        /// <summary>
        ///
        /// </summary>
        TeamSamlRoles,
        /// <summary>
        ///
        /// </summary>
        TeamSlugUpdate,
        /// <summary>
        ///
        /// </summary>
        TeamTokensInvalidated,
        /// <summary>
        ///
        /// </summary>
        TracingConfigured,
        /// <summary>
        ///
        /// </summary>
        TracingDisabled,
        /// <summary>
        ///
        /// </summary>
        TracingPaused,
        /// <summary>
        ///
        /// </summary>
        TracingResumed,
        /// <summary>
        ///
        /// </summary>
        UnlinkLoginConnection,
        /// <summary>
        ///
        /// </summary>
        UpdateAccountFlowDismissed,
        /// <summary>
        ///
        /// </summary>
        UpdateAccountFlowTriggered,
        /// <summary>
        ///
        /// </summary>
        UserAutoBlockConfigured,
        /// <summary>
        ///
        /// </summary>
        UserBlocked,
        /// <summary>
        ///
        /// </summary>
        UserDelete,
        /// <summary>
        ///
        /// </summary>
        UserDeleteRequested,
        /// <summary>
        ///
        /// </summary>
        UserEmuAccountArchived,
        /// <summary>
        ///
        /// </summary>
        UserEmuAccountDeleted,
        /// <summary>
        ///
        /// </summary>
        UserEmuAccountRecovered,
        /// <summary>
        ///
        /// </summary>
        UserEmuAccountUpdateOptedIn,
        /// <summary>
        ///
        /// </summary>
        UserEmuAccountUpdateOptedOut,
        /// <summary>
        ///
        /// </summary>
        UserEmuRecoveryEmailSent,
        /// <summary>
        ///
        /// </summary>
        UserEmuRecoveryInitiated,
        /// <summary>
        ///
        /// </summary>
        UserEmuToggled,
        /// <summary>
        ///
        /// </summary>
        UserLandingPageUpdated,
        /// <summary>
        ///
        /// </summary>
        UserMfaChallengeFailed,
        /// <summary>
        ///
        /// </summary>
        UserMfaChallengeInitiated,
        /// <summary>
        ///
        /// </summary>
        UserMfaChallengeVerified,
        /// <summary>
        ///
        /// </summary>
        UserMfaChangeFailed,
        /// <summary>
        ///
        /// </summary>
        UserMfaConfigurationUpdated,
        /// <summary>
        ///
        /// </summary>
        UserMfaRecoveryCodeUsed,
        /// <summary>
        ///
        /// </summary>
        UserMfaRecoveryCodesRegenerated,
        /// <summary>
        ///
        /// </summary>
        UserMfaRemoved,
        /// <summary>
        ///
        /// </summary>
        UserMfaSetupSkipped,
        /// <summary>
        ///
        /// </summary>
        UserMfaTotpVerificationStarted,
        /// <summary>
        ///
        /// </summary>
        UserMfaTotpVerified,
        /// <summary>
        ///
        /// </summary>
        UserPhoneRemoved,
        /// <summary>
        ///
        /// </summary>
        UserPhoneUpdated,
        /// <summary>
        ///
        /// </summary>
        UserPrimaryEmailUpdated,
        /// <summary>
        ///
        /// </summary>
        UserProviderEmailClaimEvaluated,
        /// <summary>
        ///
        /// </summary>
        UserSudoModeRemoved,
        /// <summary>
        ///
        /// </summary>
        UserTokenCreated,
        /// <summary>
        ///
        /// </summary>
        UserTokenDeleted,
        /// <summary>
        ///
        /// </summary>
        UserTokensDeleted,
        /// <summary>
        ///
        /// </summary>
        UserUnblocked,
        /// <summary>
        ///
        /// </summary>
        Username,
        /// <summary>
        ///
        /// </summary>
        V0ChatAiUsage,
        /// <summary>
        ///
        /// </summary>
        V0ChatCreated,
        /// <summary>
        ///
        /// </summary>
        V0ChatMessageSent,
        /// <summary>
        ///
        /// </summary>
        V0MigrationPaymentConfirmed,
        /// <summary>
        ///
        /// </summary>
        V0MigrationSubscriptionCompleted,
        /// <summary>
        ///
        /// </summary>
        V0SharedPoolCreditLimitDefaultUpdated,
        /// <summary>
        ///
        /// </summary>
        V0SharedPoolCreditLimitUpdated,
        /// <summary>
        ///
        /// </summary>
        VcrImageDeleted,
        /// <summary>
        ///
        /// </summary>
        VcrImagePulled,
        /// <summary>
        ///
        /// </summary>
        VcrImagePushed,
        /// <summary>
        ///
        /// </summary>
        VcrRepositoryCreated,
        /// <summary>
        ///
        /// </summary>
        VcrRepositoryDeleted,
        /// <summary>
        ///
        /// </summary>
        VcrRepositoryPermissionAdded,
        /// <summary>
        ///
        /// </summary>
        VcrRepositoryPermissionRemoved,
        /// <summary>
        ///
        /// </summary>
        VcrRepositoryPermissionsCleared,
        /// <summary>
        ///
        /// </summary>
        VcrRepositoryVisibilityChanged,
        /// <summary>
        ///
        /// </summary>
        VercelAgentElevatedPermissionsApproved,
        /// <summary>
        ///
        /// </summary>
        VercelAgentElevatedPermissionsClosed,
        /// <summary>
        ///
        /// </summary>
        VercelAgentElevatedPermissionsDenied,
        /// <summary>
        ///
        /// </summary>
        VercelAgentElevatedPermissionsRequested,
        /// <summary>
        ///
        /// </summary>
        VercelAgentSecurityFindingClosed,
        /// <summary>
        ///
        /// </summary>
        VercelAgentSecurityFindingCreated,
        /// <summary>
        ///
        /// </summary>
        VercelAgentSecurityFindingDismissed,
        /// <summary>
        ///
        /// </summary>
        VercelAgentSecurityFindingFixApplied,
        /// <summary>
        ///
        /// </summary>
        VercelAgentSecurityFindingReopened,
        /// <summary>
        ///
        /// </summary>
        VercelAgentSecurityFindingResolved,
        /// <summary>
        ///
        /// </summary>
        VercelAgentSecurityReviewPolicyDeleted,
        /// <summary>
        ///
        /// </summary>
        VercelAgentSecurityReviewPolicyUpdated,
        /// <summary>
        ///
        /// </summary>
        VercelAgentSessionCreated,
        /// <summary>
        ///
        /// </summary>
        VercelAgentTeamTrialCreditsApplied,
        /// <summary>
        ///
        /// </summary>
        VercelAppInstallationRequestDismissed,
        /// <summary>
        ///
        /// </summary>
        VercelAppInstallationRequested,
        /// <summary>
        ///
        /// </summary>
        VercelAppInstallationUpdated,
        /// <summary>
        ///
        /// </summary>
        VercelAppInstalled,
        /// <summary>
        ///
        /// </summary>
        VercelAppTokensRevoked,
        /// <summary>
        ///
        /// </summary>
        VercelAppUninstalled,
        /// <summary>
        ///
        /// </summary>
        VercelCiRepositoryGithubRunnersUpdated,
        /// <summary>
        ///
        /// </summary>
        VercelCiRepositorySettingsUpdated,
        /// <summary>
        ///
        /// </summary>
        VercelCiRunApproved,
        /// <summary>
        ///
        /// </summary>
        VercelCiRunCanceled,
        /// <summary>
        ///
        /// </summary>
        VercelCiTaskAnalysisCreated,
        /// <summary>
        ///
        /// </summary>
        VercelPostgresConnectionLimitChanged,
        /// <summary>
        ///
        /// </summary>
        VercelPostgresDatabaseCreated,
        /// <summary>
        ///
        /// </summary>
        VercelPostgresDatabaseDeleted,
        /// <summary>
        ///
        /// </summary>
        VercelPostgresDatabaseTokenCreated,
        /// <summary>
        ///
        /// </summary>
        VercelPostgresPoolTierChanged,
        /// <summary>
        ///
        /// </summary>
        VercelPostgresSqlQueryExecuted,
        /// <summary>
        ///
        /// </summary>
        VercelToolbar,
        /// <summary>
        ///
        /// </summary>
        VpcPeeringConnectionAccepted,
        /// <summary>
        ///
        /// </summary>
        VpcPeeringConnectionDeleted,
        /// <summary>
        ///
        /// </summary>
        VpcPeeringConnectionRejected,
        /// <summary>
        ///
        /// </summary>
        VpcPeeringConnectionUpdated,
        /// <summary>
        ///
        /// </summary>
        VulnerabilityBannerDismissed,
        /// <summary>
        ///
        /// </summary>
        WebAnalyticsSummarySubscriptionUpdated,
        /// <summary>
        ///
        /// </summary>
        WebAnalyticsTierUpdated,
        /// <summary>
        ///
        /// </summary>
        WebhookCreated,
        /// <summary>
        ///
        /// </summary>
        WebhookDeleted,
        /// <summary>
        ///
        /// </summary>
        WebhookUpdated,
        /// <summary>
        ///
        /// </summary>
        WorkflowDeploymentKeyAccessed,
        /// <summary>
        ///
        /// </summary>
        WorkflowRunReenqueued,
        /// <summary>
        ///
        /// </summary>
        XaaUpdated,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ListEventTypeNameExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ListEventTypeName value)
        {
            return value switch
            {
                ListEventTypeName.AccessGroupCreated => "access-group-created",
                ListEventTypeName.AccessGroupDeleted => "access-group-deleted",
                ListEventTypeName.AccessGroupProjectUpdated => "access-group-project-updated",
                ListEventTypeName.AccessGroupUpdated => "access-group-updated",
                ListEventTypeName.AccessGroupUserAdded => "access-group-user-added",
                ListEventTypeName.AccessGroupUserRemoved => "access-group-user-removed",
                ListEventTypeName.AdminAgenticProvisioningAccountUnlinked => "admin-agentic-provisioning-account-unlinked",
                ListEventTypeName.AdminObservabilityDisabled => "admin-observability-disabled",
                ListEventTypeName.AdminPlanUpdated => "admin-plan-updated",
                ListEventTypeName.AdminPreviewDeploymentSuffixClear => "admin-preview-deployment-suffix-clear",
                ListEventTypeName.AdminProjectTransferRequestCanceled => "admin-project-transfer-request-canceled",
                ListEventTypeName.AdminSamlIdpMaterialDeleted => "admin-saml-idp-material-deleted",
                ListEventTypeName.AdminSamlIdpMaterialSet => "admin-saml-idp-material-set",
                ListEventTypeName.AdminSamlLoginProviderChanged => "admin-saml-login-provider-changed",
                ListEventTypeName.AdminSamlSpSigningKeyCreated => "admin-saml-sp-signing-key-created",
                ListEventTypeName.AdminSamlSpSigningKeyUpdated => "admin-saml-sp-signing-key-updated",
                ListEventTypeName.AdminSecondaryEmailAdded => "admin-secondary-email-added",
                ListEventTypeName.AdminSecondaryEmailRemoved => "admin-secondary-email-removed",
                ListEventTypeName.AdminTeamNameUpdate => "admin-team-name-update",
                ListEventTypeName.AdminTeamSlugUpdate => "admin-team-slug-update",
                ListEventTypeName.AdminUserDelete => "admin-user-delete",
                ListEventTypeName.AdminUserPrimaryEmailUpdated => "admin-user-primary-email-updated",
                ListEventTypeName.AdminUsernameUpdated => "admin-username-updated",
                ListEventTypeName.AgenticProvisioningAccountBlocked => "agentic-provisioning-account-blocked",
                ListEventTypeName.AgenticProvisioningAccountLinked => "agentic-provisioning-account-linked",
                ListEventTypeName.AgenticProvisioningAccountRelinked => "agentic-provisioning-account-relinked",
                ListEventTypeName.AgenticProvisioningAccountUnlinked => "agentic-provisioning-account-unlinked",
                ListEventTypeName.AgenticProvisioningCredentialsRotated => "agentic-provisioning-credentials-rotated",
                ListEventTypeName.AgenticProvisioningPlanChanged => "agentic-provisioning-plan-changed",
                ListEventTypeName.AgenticProvisioningTeamCreated => "agentic-provisioning-team-created",
                ListEventTypeName.AiAgentUsageBilling => "ai-agent-usage-billing",
                ListEventTypeName.AiAgentUsageBillingConsent => "ai-agent-usage-billing-consent",
                ListEventTypeName.AiAlertInvestigation => "ai-alert-investigation",
                ListEventTypeName.AiCodeReview => "ai-code-review",
                ListEventTypeName.AiCodeReviewScope => "ai-code-review-scope",
                ListEventTypeName.AiGatewayAccessPolicyCreated => "ai-gateway-access-policy-created",
                ListEventTypeName.AiGatewayAccessPolicyDeleted => "ai-gateway-access-policy-deleted",
                ListEventTypeName.AiGatewayAccessPolicyMemberAdded => "ai-gateway-access-policy-member-added",
                ListEventTypeName.AiGatewayAccessPolicyMemberRemoved => "ai-gateway-access-policy-member-removed",
                ListEventTypeName.AiGatewayAccessPolicyUpdated => "ai-gateway-access-policy-updated",
                ListEventTypeName.AiGatewayAiTracingRetentionUpdated => "ai-gateway-ai-tracing-retention-updated",
                ListEventTypeName.AiGatewayApiKeyCreated => "ai-gateway-api-key-created",
                ListEventTypeName.AiGatewayApiKeyDeleted => "ai-gateway-api-key-deleted",
                ListEventTypeName.AiGatewayApiKeyQuotaUpdated => "ai-gateway-api-key-quota-updated",
                ListEventTypeName.AiGatewayAutoReloadUpdated => "ai-gateway-auto-reload-updated",
                ListEventTypeName.AiGatewayAutoRouterCreated => "ai-gateway-auto-router-created",
                ListEventTypeName.AiGatewayAutoRouterDeleted => "ai-gateway-auto-router-deleted",
                ListEventTypeName.AiGatewayAutoRouterUpdated => "ai-gateway-auto-router-updated",
                ListEventTypeName.AiGatewayBudgetDefaultUpdated => "ai-gateway-budget-default-updated",
                ListEventTypeName.AiGatewayByokCredentialCreated => "ai-gateway-byok-credential-created",
                ListEventTypeName.AiGatewayByokCredentialDeleted => "ai-gateway-byok-credential-deleted",
                ListEventTypeName.AiGatewayByokCredentialUpdated => "ai-gateway-byok-credential-updated",
                ListEventTypeName.AiGatewayByokModelMappingsUpdated => "ai-gateway-byok-model-mappings-updated",
                ListEventTypeName.AiGatewayCreditsPurchased => "ai-gateway-credits-purchased",
                ListEventTypeName.AiGatewayGuardrailsUpdated => "ai-gateway-guardrails-updated",
                ListEventTypeName.AiGatewayHeadquartersUpdated => "ai-gateway-headquarters-updated",
                ListEventTypeName.AiGatewayHipaaComplianceToggled => "ai-gateway-hipaa-compliance-toggled",
                ListEventTypeName.AiGatewayInferenceHooksConsentGiven => "ai-gateway-inference-hooks-consent-given",
                ListEventTypeName.AiGatewayInferenceHooksEndpointUpdated => "ai-gateway-inference-hooks-endpoint-updated",
                ListEventTypeName.AiGatewayInferenceHooksHeadersCleared => "ai-gateway-inference-hooks-headers-cleared",
                ListEventTypeName.AiGatewayInferenceHooksHeadersUpdated => "ai-gateway-inference-hooks-headers-updated",
                ListEventTypeName.AiGatewayInferenceHooksOptionChanged => "ai-gateway-inference-hooks-option-changed",
                ListEventTypeName.AiGatewayInferenceHooksPreviousSigningSecretRetired => "ai-gateway-inference-hooks-previous-signing-secret-retired",
                ListEventTypeName.AiGatewayInferenceHooksRemoved => "ai-gateway-inference-hooks-removed",
                ListEventTypeName.AiGatewayInferenceHooksSettingsUpdated => "ai-gateway-inference-hooks-settings-updated",
                ListEventTypeName.AiGatewayInferenceHooksSigningSecretCreated => "ai-gateway-inference-hooks-signing-secret-created",
                ListEventTypeName.AiGatewayInferenceHooksSigningSecretRotated => "ai-gateway-inference-hooks-signing-secret-rotated",
                ListEventTypeName.AiGatewayInferenceHooksToggled => "ai-gateway-inference-hooks-toggled",
                ListEventTypeName.AiGatewayInferenceRegionsUpdated => "ai-gateway-inference-regions-updated",
                ListEventTypeName.AiGatewayMemberBudgetChanges => "ai-gateway-member-budget-changes",
                ListEventTypeName.AiGatewayModelAllowlistModelsUpdated => "ai-gateway-model-allowlist-models-updated",
                ListEventTypeName.AiGatewayModelAllowlistToggled => "ai-gateway-model-allowlist-toggled",
                ListEventTypeName.AiGatewayModelCatalogAlertSettingsUpdated => "ai-gateway-model-catalog-alert-settings-updated",
                ListEventTypeName.AiGatewayPolicyOverrideUpdated => "ai-gateway-policy-override-updated",
                ListEventTypeName.AiGatewayPrivateModelCreated => "ai-gateway-private-model-created",
                ListEventTypeName.AiGatewayPrivateModelDeleted => "ai-gateway-private-model-deleted",
                ListEventTypeName.AiGatewayPrivateModelUpdated => "ai-gateway-private-model-updated",
                ListEventTypeName.AiGatewayPrivateProviderCreated => "ai-gateway-private-provider-created",
                ListEventTypeName.AiGatewayPrivateProviderDeleted => "ai-gateway-private-provider-deleted",
                ListEventTypeName.AiGatewayPrivateProviderUpdated => "ai-gateway-private-provider-updated",
                ListEventTypeName.AiGatewayPromptTrainingOptOutToggled => "ai-gateway-prompt-training-opt-out-toggled",
                ListEventTypeName.AiGatewayProviderAllowlistProvidersUpdated => "ai-gateway-provider-allowlist-providers-updated",
                ListEventTypeName.AiGatewayProviderAllowlistToggled => "ai-gateway-provider-allowlist-toggled",
                ListEventTypeName.AiGatewayRouterArchived => "ai-gateway-router-archived",
                ListEventTypeName.AiGatewayRouterCreated => "ai-gateway-router-created",
                ListEventTypeName.AiGatewayRouterDeleted => "ai-gateway-router-deleted",
                ListEventTypeName.AiGatewayRouterRestored => "ai-gateway-router-restored",
                ListEventTypeName.AiGatewayRouterUpdated => "ai-gateway-router-updated",
                ListEventTypeName.AiGatewayRuleCreated => "ai-gateway-rule-created",
                ListEventTypeName.AiGatewayRuleDeleted => "ai-gateway-rule-deleted",
                ListEventTypeName.AiGatewayRuleUpdated => "ai-gateway-rule-updated",
                ListEventTypeName.AiGatewayScopeBudgetUpdated => "ai-gateway-scope-budget-updated",
                ListEventTypeName.AiGatewaySystemCredentialFallbackOptOutToggled => "ai-gateway-system-credential-fallback-opt-out-toggled",
                ListEventTypeName.AiGatewayTranscriptsDefaultDisabled => "ai-gateway-transcripts-default-disabled",
                ListEventTypeName.AiGatewayTranscriptsDefaultEnabled => "ai-gateway-transcripts-default-enabled",
                ListEventTypeName.AiGatewayTranscriptsDisabled => "ai-gateway-transcripts-disabled",
                ListEventTypeName.AiGatewayTranscriptsEnabled => "ai-gateway-transcripts-enabled",
                ListEventTypeName.AiGatewayTranscriptsRetentionUpdated => "ai-gateway-transcripts-retention-updated",
                ListEventTypeName.AiGatewayVirtualModelConfigArchived => "ai-gateway-virtual-model-config-archived",
                ListEventTypeName.AiGatewayVirtualModelConfigCreated => "ai-gateway-virtual-model-config-created",
                ListEventTypeName.AiGatewayVirtualModelConfigDeleted => "ai-gateway-virtual-model-config-deleted",
                ListEventTypeName.AiGatewayVirtualModelConfigRestored => "ai-gateway-virtual-model-config-restored",
                ListEventTypeName.AiGatewayVirtualModelConfigUpdated => "ai-gateway-virtual-model-config-updated",
                ListEventTypeName.AiGatewayZeroDataRetentionToggled => "ai-gateway-zero-data-retention-toggled",
                ListEventTypeName.AiOmniagent => "ai-omniagent",
                ListEventTypeName.AiSecurityReview => "ai-security-review",
                ListEventTypeName.AiVerification => "ai-verification",
                ListEventTypeName.AlertGroupAcknowledged => "alert-group-acknowledged",
                ListEventTypeName.AlertGroupDetected => "alert-group-detected",
                ListEventTypeName.AlertGroupInvestigationCompleted => "alert-group-investigation-completed",
                ListEventTypeName.AlertGroupInvestigationRequested => "alert-group-investigation-requested",
                ListEventTypeName.AlertGroupMuteUpdated => "alert-group-mute-updated",
                ListEventTypeName.AlertGroupMuted => "alert-group-muted",
                ListEventTypeName.AlertGroupPublished => "alert-group-published",
                ListEventTypeName.AlertGroupUnacknowledged => "alert-group-unacknowledged",
                ListEventTypeName.AlertGroupUnmuted => "alert-group-unmuted",
                ListEventTypeName.AlertInvestigationProjectAllowlistUpdated => "alert-investigation-project-allowlist-updated",
                ListEventTypeName.AlertInvestigationSeverityScopeUpdated => "alert-investigation-severity-scope-updated",
                ListEventTypeName.AlertResolved => "alert-resolved",
                ListEventTypeName.AlertRuleCreated => "alert-rule-created",
                ListEventTypeName.AlertRuleDeleted => "alert-rule-deleted",
                ListEventTypeName.AlertRuleUpdated => "alert-rule-updated",
                ListEventTypeName.Alias => "alias",
                ListEventTypeName.AliasChown => "alias-chown",
                ListEventTypeName.AliasDelete => "alias-delete",
                ListEventTypeName.AliasInviteCreated => "alias-invite-created",
                ListEventTypeName.AliasInviteJoined => "alias-invite-joined",
                ListEventTypeName.AliasInviteRevoked => "alias-invite-revoked",
                ListEventTypeName.AliasProtectionBypassCreated => "alias-protection-bypass-created",
                ListEventTypeName.AliasProtectionBypassException => "alias-protection-bypass-exception",
                ListEventTypeName.AliasProtectionBypassRead => "alias-protection-bypass-read",
                ListEventTypeName.AliasProtectionBypassRegenerated => "alias-protection-bypass-regenerated",
                ListEventTypeName.AliasProtectionBypassRevoked => "alias-protection-bypass-revoked",
                ListEventTypeName.AliasSystem => "alias-system",
                ListEventTypeName.AliasUserScopedAccessDenied => "alias-user-scoped-access-denied",
                ListEventTypeName.AliasUserScopedAccessGranted => "alias-user-scoped-access-granted",
                ListEventTypeName.AliasUserScopedAccessRequested => "alias-user-scoped-access-requested",
                ListEventTypeName.AliasUserScopedAccessRevoked => "alias-user-scoped-access-revoked",
                ListEventTypeName.AliasesAssigned => "aliases-assigned",
                ListEventTypeName.ApiKeyUpdated => "api-key-updated",
                ListEventTypeName.AttackModeDisabled => "attack-mode-disabled",
                ListEventTypeName.AttackModeEnabled => "attack-mode-enabled",
                ListEventTypeName.AuditLogExportDownloaded => "audit-log-export-downloaded",
                ListEventTypeName.AuditLogExportRequested => "audit-log-export-requested",
                ListEventTypeName.AuthorizationSessionCreated => "authorization-session-created",
                ListEventTypeName.AuthorizationSessionRevoked => "authorization-session-revoked",
                ListEventTypeName.AuthorizeGitDeployment => "authorize-git-deployment",
                ListEventTypeName.AutoExposeSystemEnvs => "auto-expose-system-envs",
                ListEventTypeName.AutomationApprovalChanged => "automation-approval-changed",
                ListEventTypeName.Avatar => "avatar",
                ListEventTypeName.BillingSettingsUpdated => "billing-settings-updated",
                ListEventTypeName.BulkRedirectsSettingsUpdated => "bulk-redirects-settings-updated",
                ListEventTypeName.BulkRedirectsVersionPromoted => "bulk-redirects-version-promoted",
                ListEventTypeName.BulkRedirectsVersionRestored => "bulk-redirects-version-restored",
                ListEventTypeName.Cert => "cert",
                ListEventTypeName.CertAutorenew => "cert-autorenew",
                ListEventTypeName.CertChown => "cert-chown",
                ListEventTypeName.CertClone => "cert-clone",
                ListEventTypeName.CertDelete => "cert-delete",
                ListEventTypeName.CertRenew => "cert-renew",
                ListEventTypeName.CertReplace => "cert-replace",
                ListEventTypeName.CertSystemCreate => "cert-system-create",
                ListEventTypeName.CodeOwnersAssumeOwners => "code-owners-assume-owners",
                ListEventTypeName.CodeOwnersConfigUpdated => "code-owners-config-updated",
                ListEventTypeName.ComplianceDocumentDownloaded => "compliance-document-downloaded",
                ListEventTypeName.ComplianceDocumentPreviewed => "compliance-document-previewed",
                ListEventTypeName.ComplianceDocumentsBulkDownloaded => "compliance-documents-bulk-downloaded",
                ListEventTypeName.ConcurrentBuildsUpdate => "concurrent-builds-update",
                ListEventTypeName.ConnectApproveConnectorRequest => "connect-approve-connector-request",
                ListEventTypeName.ConnectAttachProject => "connect-attach-project",
                ListEventTypeName.ConnectBitbucket => "connect-bitbucket",
                ListEventTypeName.ConnectBitbucketApp => "connect-bitbucket-app",
                ListEventTypeName.ConnectBrandingUpdated => "connect-branding-updated",
                ListEventTypeName.ConnectCancelMcpEventSubscription => "connect-cancel-mcp-event-subscription",
                ListEventTypeName.ConnectConfigurationCreated => "connect-configuration-created",
                ListEventTypeName.ConnectConfigurationDeleted => "connect-configuration-deleted",
                ListEventTypeName.ConnectConfigurationLinkUpdated => "connect-configuration-link-updated",
                ListEventTypeName.ConnectConfigurationLinked => "connect-configuration-linked",
                ListEventTypeName.ConnectConfigurationUnlinked => "connect-configuration-unlinked",
                ListEventTypeName.ConnectConfigurationUpdated => "connect-configuration-updated",
                ListEventTypeName.ConnectCreateConnector => "connect-create-connector",
                ListEventTypeName.ConnectCreateMcpEventSubscription => "connect-create-mcp-event-subscription",
                ListEventTypeName.ConnectDeleteConnector => "connect-delete-connector",
                ListEventTypeName.ConnectDeleteConnectorRequest => "connect-delete-connector-request",
                ListEventTypeName.ConnectDeleteInstallation => "connect-delete-installation",
                ListEventTypeName.ConnectDetachProject => "connect-detach-project",
                ListEventTypeName.ConnectGithub => "connect-github",
                ListEventTypeName.ConnectGithubCustomHost => "connect-github-custom-host",
                ListEventTypeName.ConnectGithubLimited => "connect-github-limited",
                ListEventTypeName.ConnectGitlab => "connect-gitlab",
                ListEventTypeName.ConnectGitlabApp => "connect-gitlab-app",
                ListEventTypeName.ConnectImportTokens => "connect-import-tokens",
                ListEventTypeName.ConnectProvisionConnectorRequest => "connect-provision-connector-request",
                ListEventTypeName.ConnectRejectConnectorRequest => "connect-reject-connector-request",
                ListEventTypeName.ConnectRevokeAllTokens => "connect-revoke-all-tokens",
                ListEventTypeName.ConnectSubmitConnectorRequest => "connect-submit-connector-request",
                ListEventTypeName.ConnectUpdateConnector => "connect-update-connector",
                ListEventTypeName.ConnectUpdateConnectorRequest => "connect-update-connector-request",
                ListEventTypeName.ConnectUpdateTriggerDestinations => "connect-update-trigger-destinations",
                ListEventTypeName.ConnectUpsertInstallation => "connect-upsert-installation",
                ListEventTypeName.ConnectWithdrawConnectorRequest => "connect-withdraw-connector-request",
                ListEventTypeName.CustomAlertCreated => "custom-alert-created",
                ListEventTypeName.CustomAlertDeleted => "custom-alert-deleted",
                ListEventTypeName.CustomAlertUpdated => "custom-alert-updated",
                ListEventTypeName.CustomEnvironmentsSettingsUpdated => "custom-environments-settings-updated",
                ListEventTypeName.CustomMetricMetadataDeleted => "custom-metric-metadata-deleted",
                ListEventTypeName.CustomMetricMetadataUpdated => "custom-metric-metadata-updated",
                ListEventTypeName.CustomSuffixClear => "custom-suffix-clear",
                ListEventTypeName.CustomSuffixDisable => "custom-suffix-disable",
                ListEventTypeName.CustomSuffixEnable => "custom-suffix-enable",
                ListEventTypeName.CustomSuffixPending => "custom-suffix-pending",
                ListEventTypeName.CustomSuffixReady => "custom-suffix-ready",
                ListEventTypeName.DefaultPasswordProtection => "default-password-protection",
                ListEventTypeName.DefaultSsoProtection => "default-sso-protection",
                ListEventTypeName.DeployHookCreated => "deploy-hook-created",
                ListEventTypeName.DeployHookDeduped => "deploy-hook-deduped",
                ListEventTypeName.DeployHookDeleted => "deploy-hook-deleted",
                ListEventTypeName.DeployHookProcessed => "deploy-hook-processed",
                ListEventTypeName.Deployment => "deployment",
                ListEventTypeName.DeploymentCheckCreated => "deployment-check-created",
                ListEventTypeName.DeploymentCheckDeleted => "deployment-check-deleted",
                ListEventTypeName.DeploymentCheckUpdated => "deployment-check-updated",
                ListEventTypeName.DeploymentChown => "deployment-chown",
                ListEventTypeName.DeploymentCreationBlocked => "deployment-creation-blocked",
                ListEventTypeName.DeploymentDelete => "deployment-delete",
                ListEventTypeName.DeploymentPolicyBlocked => "deployment-policy-blocked",
                ListEventTypeName.DeploymentProtectionAccessRequests => "deployment-protection-access-requests",
                ListEventTypeName.DeploymentUndeleted => "deployment-undeleted",
                ListEventTypeName.DisabledIntegrationInstallationRemoved => "disabled-integration-installation-removed",
                ListEventTypeName.DisconnectBitbucketApp => "disconnect-bitbucket-app",
                ListEventTypeName.DisconnectEntire => "disconnect-entire",
                ListEventTypeName.DisconnectEntireInstallation => "disconnect-entire-installation",
                ListEventTypeName.DisconnectGithub => "disconnect-github",
                ListEventTypeName.DisconnectGithubCustomHost => "disconnect-github-custom-host",
                ListEventTypeName.DisconnectGithubLimited => "disconnect-github-limited",
                ListEventTypeName.DisconnectGitlabApp => "disconnect-gitlab-app",
                ListEventTypeName.DnsAdd => "dns-add",
                ListEventTypeName.DnsDelete => "dns-delete",
                ListEventTypeName.DnsRecordInternal => "dns-record-internal",
                ListEventTypeName.DnsUpdate => "dns-update",
                ListEventTypeName.DnsZonefileImport => "dns-zonefile-import",
                ListEventTypeName.Domain => "domain",
                ListEventTypeName.DomainBuy => "domain-buy",
                ListEventTypeName.DomainCdn => "domain-cdn",
                ListEventTypeName.DomainChown => "domain-chown",
                ListEventTypeName.DomainCustomNsChange => "domain-custom-ns-change",
                ListEventTypeName.DomainDelegated => "domain-delegated",
                ListEventTypeName.DomainDelete => "domain-delete",
                ListEventTypeName.DomainEchChange => "domain-ech-change",
                ListEventTypeName.DomainMoveIn => "domain-move-in",
                ListEventTypeName.DomainMoveOut => "domain-move-out",
                ListEventTypeName.DomainMoveOutRequestSent => "domain-move-out-request-sent",
                ListEventTypeName.DomainRenewChange => "domain-renew-change",
                ListEventTypeName.DomainServiceTypeUpdated => "domain-service-type-updated",
                ListEventTypeName.DomainTransferIn => "domain-transfer-in",
                ListEventTypeName.DomainTransferInCanceled => "domain-transfer-in-canceled",
                ListEventTypeName.DomainTransferInCompleted => "domain-transfer-in-completed",
                ListEventTypeName.DomainZoneChange => "domain-zone-change",
                ListEventTypeName.DomainZoneChangeInternal => "domain-zone-change-internal",
                ListEventTypeName.DrainCreated => "drain-created",
                ListEventTypeName.DrainDeleted => "drain-deleted",
                ListEventTypeName.DrainDisabled => "drain-disabled",
                ListEventTypeName.DrainEnabled => "drain-enabled",
                ListEventTypeName.DrainUpdated => "drain-updated",
                ListEventTypeName.DriveCreated => "drive-created",
                ListEventTypeName.DriveDeleted => "drive-deleted",
                ListEventTypeName.DriveSnapshotCreated => "drive-snapshot-created",
                ListEventTypeName.DriveSnapshotDeleted => "drive-snapshot-deleted",
                ListEventTypeName.EdgeCacheDangerouslyDeleteBySrcImages => "edge-cache-dangerously-delete-by-src-images",
                ListEventTypeName.EdgeCacheDangerouslyDeleteByTags => "edge-cache-dangerously-delete-by-tags",
                ListEventTypeName.EdgeCacheDangerouslyDeleteImmutableStatic => "edge-cache-dangerously-delete-immutable-static",
                ListEventTypeName.EdgeCacheInvalidateBySrcImages => "edge-cache-invalidate-by-src-images",
                ListEventTypeName.EdgeCacheInvalidateByTags => "edge-cache-invalidate-by-tags",
                ListEventTypeName.EdgeCachePurgeAll => "edge-cache-purge-all",
                ListEventTypeName.EdgeCacheRollbackPurge => "edge-cache-rollback-purge",
                ListEventTypeName.EdgeConfigBackupRestored => "edge-config-backup-restored",
                ListEventTypeName.EdgeConfigCreated => "edge-config-created",
                ListEventTypeName.EdgeConfigDeleted => "edge-config-deleted",
                ListEventTypeName.EdgeConfigItemsUpdated => "edge-config-items-updated",
                ListEventTypeName.EdgeConfigSchemaDeleted => "edge-config-schema-deleted",
                ListEventTypeName.EdgeConfigSchemaUpdated => "edge-config-schema-updated",
                ListEventTypeName.EdgeConfigTokenCreated => "edge-config-token-created",
                ListEventTypeName.EdgeConfigTokenDeleted => "edge-config-token-deleted",
                ListEventTypeName.EdgeConfigTransferIn => "edge-config-transfer-in",
                ListEventTypeName.EdgeConfigTransferOut => "edge-config-transfer-out",
                ListEventTypeName.EdgeConfigUpdated => "edge-config-updated",
                ListEventTypeName.Email => "email",
                ListEventTypeName.EmailNotificationRuleRemoved => "email-notification-rule-removed",
                ListEventTypeName.EmailNotificationRuleUpdated => "email-notification-rule-updated",
                ListEventTypeName.EmuMemberRemovedUnverifiedDomain => "emu-member-removed-unverified-domain",
                ListEventTypeName.EnforceDisjunctiveProductionSecrets => "enforce-disjunctive-production-secrets",
                ListEventTypeName.EnforceSensitiveEnvironmentVariables => "enforce-sensitive-environment-variables",
                ListEventTypeName.EnvVariableAdd => "env-variable-add",
                ListEventTypeName.EnvVariableDelete => "env-variable-delete",
                ListEventTypeName.EnvVariableEdit => "env-variable-edit",
                ListEventTypeName.EnvVariableMasked => "env-variable-masked",
                ListEventTypeName.EnvVariableRead => "env-variable-read",
                ListEventTypeName.EnvVariableRead_cli_dev => "env-variable-read:cli:dev",
                ListEventTypeName.EnvVariableRead_cli_env_add => "env-variable-read:cli:env:add",
                ListEventTypeName.EnvVariableRead_cli_env_ls => "env-variable-read:cli:env:ls",
                ListEventTypeName.EnvVariableRead_cli_env_pull => "env-variable-read:cli:env:pull",
                ListEventTypeName.EnvVariableRead_cli_env_rm => "env-variable-read:cli:env:rm",
                ListEventTypeName.EnvVariableRead_cli_pull => "env-variable-read:cli:pull",
                ListEventTypeName.EnvVariableRead_unknownSource => "env-variable-read:unknown-source",
                ListEventTypeName.EnvVariableRead_v0_env_pull => "env-variable-read:v0:env:pull",
                ListEventTypeName.EnvVariableRotated => "env-variable-rotated",
                ListEventTypeName.ExperimentCreated => "experiment-created",
                ListEventTypeName.ExperimentDeleted => "experiment-deleted",
                ListEventTypeName.ExperimentTransitioned => "experiment-transitioned",
                ListEventTypeName.ExperimentUpdated => "experiment-updated",
                ListEventTypeName.FirewallBypassCreated => "firewall-bypass-created",
                ListEventTypeName.FirewallBypassDeleted => "firewall-bypass-deleted",
                ListEventTypeName.FirewallConditionalBypassCreated => "firewall-conditional-bypass-created",
                ListEventTypeName.FirewallConditionalBypassDeleted => "firewall-conditional-bypass-deleted",
                ListEventTypeName.FirewallConditionalBypassUpdated => "firewall-conditional-bypass-updated",
                ListEventTypeName.FirewallConfigModified => "firewall-config-modified",
                ListEventTypeName.FirewallConfigPromoted => "firewall-config-promoted",
                ListEventTypeName.FirewallConfigRemoved => "firewall-config-removed",
                ListEventTypeName.FirewallManagedRulegroupUpdated => "firewall-managed-rulegroup-updated",
                ListEventTypeName.FirewallManagedRulesetUpdated => "firewall-managed-ruleset-updated",
                ListEventTypeName.Flag => "flag",
                ListEventTypeName.FlagArchived => "flag-archived",
                ListEventTypeName.FlagCreated => "flag-created",
                ListEventTypeName.FlagDeleted => "flag-deleted",
                ListEventTypeName.FlagUnarchived => "flag-unarchived",
                ListEventTypeName.FlagUpdated => "flag-updated",
                ListEventTypeName.FlagsConnectionCreated => "flags-connection-created",
                ListEventTypeName.FlagsConnectionDeleted => "flags-connection-deleted",
                ListEventTypeName.FlagsExplorerSubscription => "flags-explorer-subscription",
                ListEventTypeName.FlagsLayerCreated => "flags-layer-created",
                ListEventTypeName.FlagsLayerDeleted => "flags-layer-deleted",
                ListEventTypeName.FlagsLayerUpdated => "flags-layer-updated",
                ListEventTypeName.FlagsOverridesSigned => "flags-overrides-signed",
                ListEventTypeName.FlagsSdkKey => "flags-sdk-key",
                ListEventTypeName.FlagsSdkKeyAdded => "flags-sdk-key-added",
                ListEventTypeName.FlagsSdkKeyDeleted => "flags-sdk-key-deleted",
                ListEventTypeName.FlagsSdkKeyRead => "flags-sdk-key-read",
                ListEventTypeName.FlagsSegment => "flags-segment",
                ListEventTypeName.FlagsSettings => "flags-settings",
                ListEventTypeName.FlagsTransferred => "flags-transferred",
                ListEventTypeName.FlatRateCdnAutoUpgradeConsent => "flat-rate-cdn-auto-upgrade-consent",
                ListEventTypeName.FlatRateCdnMigrationOptOut => "flat-rate-cdn-migration-opt-out",
                ListEventTypeName.GitIntegrationRepoPush => "git-integration-repo-push",
                ListEventTypeName.GitRepositoryClaimUpdated => "git-repository-claim-updated",
                ListEventTypeName.GitAccountIntegrationLinkAdded => "git_account_integration_link_added",
                ListEventTypeName.GlobalConfigBackupRestored => "global-config-backup-restored",
                ListEventTypeName.GlobalConfigCreated => "global-config-created",
                ListEventTypeName.GlobalConfigDeleted => "global-config-deleted",
                ListEventTypeName.GlobalConfigItemsUpdated => "global-config-items-updated",
                ListEventTypeName.GlobalConfigSchemaDeleted => "global-config-schema-deleted",
                ListEventTypeName.GlobalConfigSchemaUpdated => "global-config-schema-updated",
                ListEventTypeName.GlobalConfigTokenCreated => "global-config-token-created",
                ListEventTypeName.GlobalConfigTokenDeleted => "global-config-token-deleted",
                ListEventTypeName.GlobalConfigTransferIn => "global-config-transfer-in",
                ListEventTypeName.GlobalConfigTransferOut => "global-config-transfer-out",
                ListEventTypeName.GlobalConfigUpdated => "global-config-updated",
                ListEventTypeName.InstantRollbackCreated => "instant-rollback-created",
                ListEventTypeName.IntegrationAccessTokenSettingsUpdated => "integration-access-token-settings-updated",
                ListEventTypeName.IntegrationConfigurationCredentialRevoked => "integration-configuration-credential-revoked",
                ListEventTypeName.IntegrationConfigurationCredentialRotated => "integration-configuration-credential-rotated",
                ListEventTypeName.IntegrationConfigurationOwnerChanged => "integration-configuration-owner-changed",
                ListEventTypeName.IntegrationConfigurationScopeChangeConfirmed => "integration-configuration-scope-change-confirmed",
                ListEventTypeName.IntegrationConfigurationTransferInSuccess => "integration-configuration-transfer-in-success",
                ListEventTypeName.IntegrationConfigurationTransferOutSuccess => "integration-configuration-transfer-out-success",
                ListEventTypeName.IntegrationConfigurationsDisabled => "integration-configurations-disabled",
                ListEventTypeName.IntegrationInstallationBillingPlanUpdated => "integration-installation-billing-plan-updated",
                ListEventTypeName.IntegrationInstallationCompleted => "integration-installation-completed",
                ListEventTypeName.IntegrationInstallationPermissionUpdated => "integration-installation-permission-updated",
                ListEventTypeName.IntegrationInstallationRemoved => "integration-installation-removed",
                ListEventTypeName.IntegrationPreviousSecretRevoked => "integration-previous-secret-revoked",
                ListEventTypeName.IntegrationResourceRedisCommandExecuted => "integration-resource-redis-command-executed",
                ListEventTypeName.IntegrationResourceSqlQueryExecuted => "integration-resource-sql-query-executed",
                ListEventTypeName.IntegrationResourceTokenMinted => "integration-resource-token-minted",
                ListEventTypeName.IntegrationResourceTokenRotationPolicyUpdated => "integration-resource-token-rotation-policy-updated",
                ListEventTypeName.IntegrationResourceTokenSigningKeyActivated => "integration-resource-token-signing-key-activated",
                ListEventTypeName.IntegrationResourceTokenSigningKeyRotated => "integration-resource-token-signing-key-rotated",
                ListEventTypeName.IntegrationScopeChanged => "integration-scope-changed",
                ListEventTypeName.IntegrationSecretRotated => "integration-secret-rotated",
                ListEventTypeName.InvoiceModified => "invoice-modified",
                ListEventTypeName.InvoiceRefunded => "invoice-refunded",
                ListEventTypeName.InvoiceReissued => "invoice-reissued",
                ListEventTypeName.KmsIssuerCreated => "kms-issuer-created",
                ListEventTypeName.KmsIssuerDeleted => "kms-issuer-deleted",
                ListEventTypeName.KmsIssuerKeyActivated => "kms-issuer-key-activated",
                ListEventTypeName.KmsIssuerKeyCreated => "kms-issuer-key-created",
                ListEventTypeName.KmsIssuerKeyRevoked => "kms-issuer-key-revoked",
                ListEventTypeName.KmsIssuerKeyRotated => "kms-issuer-key-rotated",
                ListEventTypeName.KmsIssuerPolicyCreated => "kms-issuer-policy-created",
                ListEventTypeName.KmsIssuerPolicyDeleted => "kms-issuer-policy-deleted",
                ListEventTypeName.KmsIssuerPolicyUpdated => "kms-issuer-policy-updated",
                ListEventTypeName.KmsIssuerUpdated => "kms-issuer-updated",
                ListEventTypeName.LogDrainCreated => "log-drain-created",
                ListEventTypeName.LogDrainDeleted => "log-drain-deleted",
                ListEventTypeName.LogDrainDisabled => "log-drain-disabled",
                ListEventTypeName.LogDrainEnabled => "log-drain-enabled",
                ListEventTypeName.Login => "login",
                ListEventTypeName.LoginConnectionLinked => "login-connection-linked",
                ListEventTypeName.LoginConnectionUnlinked => "login-connection-unlinked",
                ListEventTypeName.ManagedProjectConfigUpdated => "managed-project-config-updated",
                ListEventTypeName.ManagedProjectRequestTokenCreated => "managed-project-request-token-created",
                ListEventTypeName.ManualDeploymentPromotionCreated => "manual-deployment-promotion-created",
                ListEventTypeName.MarketplaceAutoCardCollectionUpdated => "marketplace-auto-card-collection-updated",
                ListEventTypeName.MarketplaceBillingCollectionUpdated => "marketplace-billing-collection-updated",
                ListEventTypeName.MarketplaceFlexCommitOptIn => "marketplace-flex-commit-opt-in",
                ListEventTypeName.MarketplaceIntegrationAllowlistUpdated => "marketplace-integration-allowlist-updated",
                ListEventTypeName.MessageboardChannelCreated => "messageboard-channel-created",
                ListEventTypeName.MessageboardChannelUpdated => "messageboard-channel-updated",
                ListEventTypeName.MessageboardCreated => "messageboard-created",
                ListEventTypeName.MessageboardDeleted => "messageboard-deleted",
                ListEventTypeName.MessageboardGrantCreated => "messageboard-grant-created",
                ListEventTypeName.MessageboardGrantRevoked => "messageboard-grant-revoked",
                ListEventTypeName.MessageboardGrantUpdated => "messageboard-grant-updated",
                ListEventTypeName.MessageboardPrivateChannelCreated => "messageboard-private-channel-created",
                ListEventTypeName.MessageboardPrivateChannelUpdated => "messageboard-private-channel-updated",
                ListEventTypeName.MessageboardPrivateCreated => "messageboard-private-created",
                ListEventTypeName.MessageboardPrivateDeleted => "messageboard-private-deleted",
                ListEventTypeName.MessageboardPrivateGrantCreated => "messageboard-private-grant-created",
                ListEventTypeName.MessageboardPrivateGrantRevoked => "messageboard-private-grant-revoked",
                ListEventTypeName.MessageboardPrivateGrantUpdated => "messageboard-private-grant-updated",
                ListEventTypeName.MessageboardPrivateProjectGranted => "messageboard-private-project-granted",
                ListEventTypeName.MessageboardPrivateProjectRevoked => "messageboard-private-project-revoked",
                ListEventTypeName.MessageboardPrivateRestored => "messageboard-private-restored",
                ListEventTypeName.MessageboardPrivateSyncCreated => "messageboard-private-sync-created",
                ListEventTypeName.MessageboardPrivateSyncRemoved => "messageboard-private-sync-removed",
                ListEventTypeName.MessageboardPrivateUpdated => "messageboard-private-updated",
                ListEventTypeName.MessageboardProjectChannelCreated => "messageboard-project-channel-created",
                ListEventTypeName.MessageboardProjectCreated => "messageboard-project-created",
                ListEventTypeName.MessageboardProjectGranted => "messageboard-project-granted",
                ListEventTypeName.MessageboardProjectPrivateChannelCreated => "messageboard-project-private-channel-created",
                ListEventTypeName.MessageboardProjectRevoked => "messageboard-project-revoked",
                ListEventTypeName.MessageboardRestored => "messageboard-restored",
                ListEventTypeName.MessageboardSchemaRegistered => "messageboard-schema-registered",
                ListEventTypeName.MessageboardSyncCreated => "messageboard-sync-created",
                ListEventTypeName.MessageboardSyncRemoved => "messageboard-sync-removed",
                ListEventTypeName.MessageboardUpdated => "messageboard-updated",
                ListEventTypeName.MessageboardVisibilityUpdated => "messageboard-visibility-updated",
                ListEventTypeName.MicrofrontendGroupAdded => "microfrontend-group-added",
                ListEventTypeName.MicrofrontendGroupDeleted => "microfrontend-group-deleted",
                ListEventTypeName.MicrofrontendGroupUpdated => "microfrontend-group-updated",
                ListEventTypeName.MicrofrontendProjectAddedToGroup => "microfrontend-project-added-to-group",
                ListEventTypeName.MicrofrontendProjectRemovedFromGroup => "microfrontend-project-removed-from-group",
                ListEventTypeName.MicrofrontendProjectUpdated => "microfrontend-project-updated",
                ListEventTypeName.MonitoringAlertUpdated => "monitoring-alert-updated",
                ListEventTypeName.MonitoringDisabled => "monitoring-disabled",
                ListEventTypeName.MonitoringEnabled => "monitoring-enabled",
                ListEventTypeName.OauthAppConnectionCreated => "oauth-app-connection-created",
                ListEventTypeName.OauthAppConnectionRemoved => "oauth-app-connection-removed",
                ListEventTypeName.OauthAppConnectionUpdated => "oauth-app-connection-updated",
                ListEventTypeName.OauthAppCreated => "oauth-app-created",
                ListEventTypeName.OauthAppDeleted => "oauth-app-deleted",
                ListEventTypeName.OauthAppSecretDeleted => "oauth-app-secret-deleted",
                ListEventTypeName.OauthAppSecretGenerated => "oauth-app-secret-generated",
                ListEventTypeName.OauthAppTokenCreated => "oauth-app-token-created",
                ListEventTypeName.OauthAppUpdated => "oauth-app-updated",
                ListEventTypeName.ObservabilityDisabled => "observability-disabled",
                ListEventTypeName.ObservabilityEnabled => "observability-enabled",
                ListEventTypeName.ObservabilityPlusProjectDisabled => "observability-plus-project-disabled",
                ListEventTypeName.ObservabilityPlusProjectEnabled => "observability-plus-project-enabled",
                ListEventTypeName.OidcPolicyCreated => "oidc-policy-created",
                ListEventTypeName.OidcPolicyDeleted => "oidc-policy-deleted",
                ListEventTypeName.OidcPolicyUpdated => "oidc-policy-updated",
                ListEventTypeName.OidcPolicyUsedToObtainAppToken => "oidc-policy-used-to-obtain-app-token",
                ListEventTypeName.OrgFirewallConfigModified => "org-firewall-config-modified",
                ListEventTypeName.OrgFirewallConfigPromoted => "org-firewall-config-promoted",
                ListEventTypeName.OrganizationAdminGrant => "organization-admin-grant",
                ListEventTypeName.OrganizationAdminInviteRevoked => "organization-admin-invite-revoked",
                ListEventTypeName.OrganizationAdminRemoved => "organization-admin-removed",
                ListEventTypeName.OrganizationAvatarUpdate => "organization-avatar-update",
                ListEventTypeName.OrganizationCreate => "organization-create",
                ListEventTypeName.OrganizationDelete => "organization-delete",
                ListEventTypeName.OrganizationDomainVerificationCreated => "organization-domain-verification-created",
                ListEventTypeName.OrganizationDomainVerificationDeleted => "organization-domain-verification-deleted",
                ListEventTypeName.OrganizationDomainVerificationVerified => "organization-domain-verification-verified",
                ListEventTypeName.OrganizationDsyncActivate => "organization-dsync-activate",
                ListEventTypeName.OrganizationDsyncDelete => "organization-dsync-delete",
                ListEventTypeName.OrganizationDsyncGroupDelete => "organization-dsync-group-delete",
                ListEventTypeName.OrganizationDsyncGroupUpsert => "organization-dsync-group-upsert",
                ListEventTypeName.OrganizationDsyncSyncStart => "organization-dsync-sync-start",
                ListEventTypeName.OrganizationEmuDomainsMerged => "organization-emu-domains-merged",
                ListEventTypeName.OrganizationEmuTeamUpdated => "organization-emu-team-updated",
                ListEventTypeName.OrganizationEmuUpdated => "organization-emu-updated",
                ListEventTypeName.OrganizationMfaUpdated => "organization-mfa-updated",
                ListEventTypeName.OrganizationNameUpdate => "organization-name-update",
                ListEventTypeName.OrganizationSlugUpdate => "organization-slug-update",
                ListEventTypeName.OrganizationSsoAdopted => "organization-sso-adopted",
                ListEventTypeName.OrganizationSsoDeleted => "organization-sso-deleted",
                ListEventTypeName.OrganizationSsoEnforced => "organization-sso-enforced",
                ListEventTypeName.OrganizationSsoNewTeamsUpdate => "organization-sso-new-teams-update",
                ListEventTypeName.OrganizationTeamAdd => "organization-team-add",
                ListEventTypeName.OrganizationTeamCreate => "organization-team-create",
                ListEventTypeName.OrganizationTeamDelete => "organization-team-delete",
                ListEventTypeName.OrganizationTeamDsyncUpdate => "organization-team-dsync-update",
                ListEventTypeName.OrganizationTeamSsoUpdate => "organization-team-sso-update",
                ListEventTypeName.OrganizationUpdateAccountFlowDismissed => "organization-update-account-flow-dismissed",
                ListEventTypeName.OrganizationUpdateAccountFlowTriggered => "organization-update-account-flow-triggered",
                ListEventTypeName.OwnerBlocked => "owner-blocked",
                ListEventTypeName.OwnerSoftBlocked => "owner-soft-blocked",
                ListEventTypeName.OwnerSoftUnblocked => "owner-soft-unblocked",
                ListEventTypeName.OwnerUnblocked => "owner-unblocked",
                ListEventTypeName.PageIntegrityConfigUpdated => "page-integrity-config-updated",
                ListEventTypeName.PageIntegrityHeaderApproved => "page-integrity-header-approved",
                ListEventTypeName.PageIntegrityHeaderRejected => "page-integrity-header-rejected",
                ListEventTypeName.PageIntegrityInventoryCleared => "page-integrity-inventory-cleared",
                ListEventTypeName.PageIntegrityResourceApproved => "page-integrity-resource-approved",
                ListEventTypeName.PageIntegrityResourceDeleted => "page-integrity-resource-deleted",
                ListEventTypeName.PageIntegrityResourceRejected => "page-integrity-resource-rejected",
                ListEventTypeName.PageIntegrityScriptApprovalRuleCreated => "page-integrity-script-approval-rule-created",
                ListEventTypeName.PageIntegrityScriptApprovalRuleDeleted => "page-integrity-script-approval-rule-deleted",
                ListEventTypeName.PasskeyCreated => "passkey-created",
                ListEventTypeName.PasskeyDeleted => "passkey-deleted",
                ListEventTypeName.PasskeyUpdated => "passkey-updated",
                ListEventTypeName.PassportAccessGranted => "passport-access-granted",
                ListEventTypeName.PasswordProtectionDisabled => "password-protection-disabled",
                ListEventTypeName.PasswordProtectionEnabled => "password-protection-enabled",
                ListEventTypeName.PaymentMethodAdded => "payment-method-added",
                ListEventTypeName.PaymentMethodDefaultUpdated => "payment-method-default-updated",
                ListEventTypeName.PaymentMethodRemoved => "payment-method-removed",
                ListEventTypeName.PerimeterCreated => "perimeter-created",
                ListEventTypeName.PerimeterDeleted => "perimeter-deleted",
                ListEventTypeName.PerimeterRenamed => "perimeter-renamed",
                ListEventTypeName.PerimeterRolledBack => "perimeter-rolled-back",
                ListEventTypeName.PerimeterUpdated => "perimeter-updated",
                ListEventTypeName.Plan => "plan",
                ListEventTypeName.PlanCancelationScheduled => "plan-cancelation-scheduled",
                ListEventTypeName.PlanCancelationUnscheduled => "plan-cancelation-unscheduled",
                ListEventTypeName.PreviewDeploymentSuffixDisabled => "preview-deployment-suffix-disabled",
                ListEventTypeName.PreviewDeploymentSuffixEnabled => "preview-deployment-suffix-enabled",
                ListEventTypeName.PreviewDeploymentSuffixUpdate => "preview-deployment-suffix-update",
                ListEventTypeName.PrivatelinkEndpointCreated => "privatelink-endpoint-created",
                ListEventTypeName.PrivatelinkEndpointDeleted => "privatelink-endpoint-deleted",
                ListEventTypeName.PrivatelinkEndpointReconciled => "privatelink-endpoint-reconciled",
                ListEventTypeName.PrivatelinkEndpointUpdated => "privatelink-endpoint-updated",
                ListEventTypeName.ProductPaused => "product-paused",
                ListEventTypeName.ProductResumed => "product-resumed",
                ListEventTypeName.ProductionBranchUpdated => "production-branch-updated",
                ListEventTypeName.ProjectAddAlias => "project-add-alias",
                ListEventTypeName.ProjectAddRedirect => "project-add-redirect",
                ListEventTypeName.ProjectAffectedProjectsDeploymentsUpdated => "project-affected-projects-deployments-updated",
                ListEventTypeName.ProjectAliasConfiguredChange => "project-alias-configured-change",
                ListEventTypeName.ProjectAnalyticsDisabled => "project-analytics-disabled",
                ListEventTypeName.ProjectAnalyticsEnabled => "project-analytics-enabled",
                ListEventTypeName.ProjectAutoAssignCustomProductionDomainsUpdated => "project-auto-assign-custom-production-domains-updated",
                ListEventTypeName.ProjectAutomationBypass => "project-automation-bypass",
                ListEventTypeName.ProjectAvatarDarkModeUpdate => "project-avatar-dark-mode-update",
                ListEventTypeName.ProjectAvatarUpdate => "project-avatar-update",
                ListEventTypeName.ProjectBuildCommandUpdated => "project-build-command-updated",
                ListEventTypeName.ProjectBuildLogsAndSourceProtectionUpdated => "project-build-logs-and-source-protection-updated",
                ListEventTypeName.ProjectBuildMachineArchitectureUpdated => "project-build-machine-architecture-updated",
                ListEventTypeName.ProjectBuildMachineUpdated => "project-build-machine-updated",
                ListEventTypeName.ProjectCardWidgetPreferenceUpdated => "project-card-widget-preference-updated",
                ListEventTypeName.ProjectClientCertDelete => "project-client-cert-delete",
                ListEventTypeName.ProjectClientCertUpload => "project-client-cert-upload",
                ListEventTypeName.ProjectConnectConfigurations => "project-connect-configurations",
                ListEventTypeName.ProjectConsolidatedGitCommitStatusUpdated => "project-consolidated-git-commit-status-updated",
                ListEventTypeName.ProjectCreated => "project-created",
                ListEventTypeName.ProjectCronJobsToggled => "project-cron-jobs-toggled",
                ListEventTypeName.ProjectCustomEnvironmentCreated => "project-custom-environment-created",
                ListEventTypeName.ProjectCustomEnvironmentDeleted => "project-custom-environment-deleted",
                ListEventTypeName.ProjectCustomEnvironmentSchedulesDefaultUpdated => "project-custom-environment-schedules-default-updated",
                ListEventTypeName.ProjectCustomEnvironmentUpdated => "project-custom-environment-updated",
                ListEventTypeName.ProjectCustomerSuccessCodeVisibilityUpdated => "project-customer-success-code-visibility-updated",
                ListEventTypeName.ProjectDelete => "project-delete",
                ListEventTypeName.ProjectDeploymentPolicyUpdated => "project-deployment-policy-updated",
                ListEventTypeName.ProjectDeploymentRetentionUpdated => "project-deployment-retention-updated",
                ListEventTypeName.ProjectDirectoryListing => "project-directory-listing",
                ListEventTypeName.ProjectDomainDeleted => "project-domain-deleted",
                ListEventTypeName.ProjectDomainMoved => "project-domain-moved",
                ListEventTypeName.ProjectDomainUnverified => "project-domain-unverified",
                ListEventTypeName.ProjectDomainUpdated => "project-domain-updated",
                ListEventTypeName.ProjectDomainVerified => "project-domain-verified",
                ListEventTypeName.ProjectElasticConcurrencyUpdated => "project-elastic-concurrency-updated",
                ListEventTypeName.ProjectExpirationLocked => "project-expiration-locked",
                ListEventTypeName.ProjectExpirationReached => "project-expiration-reached",
                ListEventTypeName.ProjectExpirationRemoved => "project-expiration-removed",
                ListEventTypeName.ProjectExpirationScheduled => "project-expiration-scheduled",
                ListEventTypeName.ProjectExpirationUnlocked => "project-expiration-unlocked",
                ListEventTypeName.ProjectExternalRewriteCachingUpdated => "project-external-rewrite-caching-updated",
                ListEventTypeName.ProjectFrameworkUpdated => "project-framework-updated",
                ListEventTypeName.ProjectFunctionCpuMemory => "project-function-cpu-memory",
                ListEventTypeName.ProjectFunctionFailover => "project-function-failover",
                ListEventTypeName.ProjectFunctionMaxDuration => "project-function-max-duration",
                ListEventTypeName.ProjectFunctionRegions => "project-function-regions",
                ListEventTypeName.ProjectFunctionsBetaUpdated => "project-functions-beta-updated",
                ListEventTypeName.ProjectFunctionsFluidDisabled => "project-functions-fluid-disabled",
                ListEventTypeName.ProjectFunctionsFluidEnabled => "project-functions-fluid-enabled",
                ListEventTypeName.ProjectGitCommitCommentsToggled => "project-git-commit-comments-toggled",
                ListEventTypeName.ProjectGitCommitStatusToggled => "project-git-commit-status-toggled",
                ListEventTypeName.ProjectGitCreateDeploymentsToggled => "project-git-create-deployments-toggled",
                ListEventTypeName.ProjectGitCredentialAttestationCreated => "project-git-credential-attestation-created",
                ListEventTypeName.ProjectGitCredentialAttestationDeleted => "project-git-credential-attestation-deleted",
                ListEventTypeName.ProjectGitCredentialBoundCreated => "project-git-credential-bound-created",
                ListEventTypeName.ProjectGitCredentialBoundDeleted => "project-git-credential-bound-deleted",
                ListEventTypeName.ProjectGitCredentialBoundUpdated => "project-git-credential-bound-updated",
                ListEventTypeName.ProjectGitCredentialGrantAttestationRevoked => "project-git-credential-grant-attestation-revoked",
                ListEventTypeName.ProjectGitCredentialGrantAttested => "project-git-credential-grant-attested",
                ListEventTypeName.ProjectGitCredentialGrantCreated => "project-git-credential-grant-created",
                ListEventTypeName.ProjectGitCredentialGrantDeleted => "project-git-credential-grant-deleted",
                ListEventTypeName.ProjectGitCredentialGrantUpdated => "project-git-credential-grant-updated",
                ListEventTypeName.ProjectGitCredentialTokenMinted => "project-git-credential-token-minted",
                ListEventTypeName.ProjectGitForkProtectionUpdated => "project-git-fork-protection-updated",
                ListEventTypeName.ProjectGitLfsToggled => "project-git-lfs-toggled",
                ListEventTypeName.ProjectGitPrCommentsToggled => "project-git-pr-comments-toggled",
                ListEventTypeName.ProjectGitRepositoryConnected => "project-git-repository-connected",
                ListEventTypeName.ProjectGitRepositoryDisconnected => "project-git-repository-disconnected",
                ListEventTypeName.ProjectGitRepositoryDispatchEventsToggled => "project-git-repository-dispatch-events-toggled",
                ListEventTypeName.ProjectGitRequireVerifiedCommitsToggled => "project-git-require-verified-commits-toggled",
                ListEventTypeName.ProjectIgnoredBuildStepUpdated => "project-ignored-build-step-updated",
                ListEventTypeName.ProjectInstallCommandUpdated => "project-install-command-updated",
                ListEventTypeName.ProjectMemberAdded => "project-member-added",
                ListEventTypeName.ProjectMemberInvited => "project-member-invited",
                ListEventTypeName.ProjectMemberRemoved => "project-member-removed",
                ListEventTypeName.ProjectMemberRemovedBatch => "project-member-removed-batch",
                ListEventTypeName.ProjectMemberUpdated => "project-member-updated",
                ListEventTypeName.ProjectMoveInSuccess => "project-move-in-success",
                ListEventTypeName.ProjectMoveOutFailed => "project-move-out-failed",
                ListEventTypeName.ProjectMoveOutStarted => "project-move-out-started",
                ListEventTypeName.ProjectMoveOutSuccess => "project-move-out-success",
                ListEventTypeName.ProjectName => "project-name",
                ListEventTypeName.ProjectNodeVersionUpdated => "project-node-version-updated",
                ListEventTypeName.ProjectOidcIssuerModeUpdated => "project-oidc-issuer-mode-updated",
                ListEventTypeName.ProjectOidcTokenCreated => "project-oidc-token-created",
                ListEventTypeName.ProjectOptionsAllowlist => "project-options-allowlist",
                ListEventTypeName.ProjectOutputDirectoryUpdated => "project-output-directory-updated",
                ListEventTypeName.ProjectPassportUpdated => "project-passport-updated",
                ListEventTypeName.ProjectPasswordProtection => "project-password-protection",
                ListEventTypeName.ProjectPaused => "project-paused",
                ListEventTypeName.ProjectPerimetersUpdated => "project-perimeters-updated",
                ListEventTypeName.ProjectPreviewDeploymentSuffix => "project-preview-deployment-suffix",
                ListEventTypeName.ProjectPreviewEnvironmentBranchTrackingUpdated => "project-preview-environment-branch-tracking-updated",
                ListEventTypeName.ProjectPrioritizeProductionBuildsUpdated => "project-prioritize-production-builds-updated",
                ListEventTypeName.ProjectProgramEnrollmentChanged => "project-program-enrollment-changed",
                ListEventTypeName.ProjectProtectedSourcemapsUpdated => "project-protected-sourcemaps-updated",
                ListEventTypeName.ProjectRemoveVercelRequestHeadersUpdated => "project-remove-vercel-request-headers-updated",
                ListEventTypeName.ProjectRollbackDescriptionUpdated => "project-rollback-description-updated",
                ListEventTypeName.ProjectRollingReleaseAborted => "project-rolling-release-aborted",
                ListEventTypeName.ProjectRollingReleaseApproved => "project-rolling-release-approved",
                ListEventTypeName.ProjectRollingReleaseCompleted => "project-rolling-release-completed",
                ListEventTypeName.ProjectRollingReleaseConfigured => "project-rolling-release-configured",
                ListEventTypeName.ProjectRollingReleaseContinued => "project-rolling-release-continued",
                ListEventTypeName.ProjectRollingReleaseDisabled => "project-rolling-release-disabled",
                ListEventTypeName.ProjectRollingReleaseEnabled => "project-rolling-release-enabled",
                ListEventTypeName.ProjectRollingReleasePaused => "project-rolling-release-paused",
                ListEventTypeName.ProjectRollingReleaseStarted => "project-rolling-release-started",
                ListEventTypeName.ProjectRollingReleaseTimer => "project-rolling-release-timer",
                ListEventTypeName.ProjectRootDirectoryUpdated => "project-root-directory-updated",
                ListEventTypeName.ProjectRoutesVersionPromoted => "project-routes-version-promoted",
                ListEventTypeName.ProjectRoutesVersionRestored => "project-routes-version-restored",
                ListEventTypeName.ProjectSandboxConfigUpdated => "project-sandbox-config-updated",
                ListEventTypeName.ProjectSandboxUrlProtectionUpdated => "project-sandbox-url-protection-updated",
                ListEventTypeName.ProjectSkewProtectionAllowedDomainsUpdated => "project-skew-protection-allowed-domains-updated",
                ListEventTypeName.ProjectSkewProtectionMaxAgeUpdated => "project-skew-protection-max-age-updated",
                ListEventTypeName.ProjectSkewProtectionThresholdUpdated => "project-skew-protection-threshold-updated",
                ListEventTypeName.ProjectSourceFilesOutsideRootDirectoryUpdated => "project-source-files-outside-root-directory-updated",
                ListEventTypeName.ProjectSpeedInsightsDisabled => "project-speed-insights-disabled",
                ListEventTypeName.ProjectSpeedInsightsEnabled => "project-speed-insights-enabled",
                ListEventTypeName.ProjectSpeedInsightsFreeDataStarted => "project-speed-insights-free-data-started",
                ListEventTypeName.ProjectSsoProtection => "project-sso-protection",
                ListEventTypeName.ProjectStaticIpsUpdated => "project-static-ips-updated",
                ListEventTypeName.ProjectTransferRequestAccepted => "project-transfer-request-accepted",
                ListEventTypeName.ProjectTransferRequestCanceled => "project-transfer-request-canceled",
                ListEventTypeName.ProjectTransferRequestCreated => "project-transfer-request-created",
                ListEventTypeName.ProjectTransferRequestRejected => "project-transfer-request-rejected",
                ListEventTypeName.ProjectTransferRequestRejectedByDestination => "project-transfer-request-rejected-by-destination",
                ListEventTypeName.ProjectTrustedIps => "project-trusted-ips",
                ListEventTypeName.ProjectTrustedSources => "project-trusted-sources",
                ListEventTypeName.ProjectUnpaused => "project-unpaused",
                ListEventTypeName.ProjectWebAnalyticsDisabled => "project-web-analytics-disabled",
                ListEventTypeName.ProjectWebAnalyticsEnabled => "project-web-analytics-enabled",
                ListEventTypeName.ProtectedGitScopeAdded => "protected-git-scope-added",
                ListEventTypeName.ProtectedGitScopeRemoved => "protected-git-scope-removed",
                ListEventTypeName.RepositoryCiEnvVariableCreate => "repository-ci-env-variable-create",
                ListEventTypeName.RepositoryCiEnvVariableDelete => "repository-ci-env-variable-delete",
                ListEventTypeName.RepositoryCiEnvVariableUpdate => "repository-ci-env-variable-update",
                ListEventTypeName.RuntimeCachePurgeAll => "runtime-cache-purge-all",
                ListEventTypeName.SamlConnectionCreated => "saml-connection-created",
                ListEventTypeName.SamlConnectionDeleted => "saml-connection-deleted",
                ListEventTypeName.SamlIdpMaterialDeleted => "saml-idp-material-deleted",
                ListEventTypeName.SamlIdpMaterialPendingSet => "saml-idp-material-pending-set",
                ListEventTypeName.SamlIdpMaterialSet => "saml-idp-material-set",
                ListEventTypeName.SamlIdpMaterialSystemDeleted => "saml-idp-material-system-deleted",
                ListEventTypeName.SamlIdpMaterialSystemSet => "saml-idp-material-system-set",
                ListEventTypeName.SamlLoginProviderChanged => "saml-login-provider-changed",
                ListEventTypeName.SandboxAiGatewayCredentialsConfigured => "sandbox-ai-gateway-credentials-configured",
                ListEventTypeName.SandboxAliasAssigned => "sandbox-alias-assigned",
                ListEventTypeName.SandboxAliasDelete => "sandbox-alias-delete",
                ListEventTypeName.SandboxDriveCreated => "sandbox-drive-created",
                ListEventTypeName.SandboxDriveDeleted => "sandbox-drive-deleted",
                ListEventTypeName.SandboxDriveSnapshotCreated => "sandbox-drive-snapshot-created",
                ListEventTypeName.SandboxDriveSnapshotDeleted => "sandbox-drive-snapshot-deleted",
                ListEventTypeName.SandboxExpiryNotificationLeadTimeUpdated => "sandbox-expiry-notification-lead-time-updated",
                ListEventTypeName.SandboxNpmCredentialsConfigured => "sandbox-npm-credentials-configured",
                ListEventTypeName.SandboxProcessesUpdated => "sandbox-processes-updated",
                ListEventTypeName.SandboxSignedCommitIdentityConfigured => "sandbox-signed-commit-identity-configured",
                ListEventTypeName.SandboxSnapshotRegionsUpdated => "sandbox-snapshot-regions-updated",
                ListEventTypeName.Scale => "scale",
                ListEventTypeName.ScaleAuto => "scale-auto",
                ListEventTypeName.ScheduleCreated => "schedule-created",
                ListEventTypeName.ScheduleDeleted => "schedule-deleted",
                ListEventTypeName.ScheduleDisabled => "schedule-disabled",
                ListEventTypeName.ScheduleEnabled => "schedule-enabled",
                ListEventTypeName.ScheduleInvoked => "schedule-invoked",
                ListEventTypeName.SchedulePayloadRead => "schedule-payload-read",
                ListEventTypeName.ScheduleUpdated => "schedule-updated",
                ListEventTypeName.SecondaryEmailAdded => "secondary-email-added",
                ListEventTypeName.SecondaryEmailRemoved => "secondary-email-removed",
                ListEventTypeName.SecondaryEmailVerified => "secondary-email-verified",
                ListEventTypeName.SecretAdd => "secret-add",
                ListEventTypeName.SecretDelete => "secret-delete",
                ListEventTypeName.SecretRename => "secret-rename",
                ListEventTypeName.SecurityListCreated => "security-list-created",
                ListEventTypeName.SecurityListDeleted => "security-list-deleted",
                ListEventTypeName.SecurityListUpdated => "security-list-updated",
                ListEventTypeName.SecurityPlusUpdated => "security-plus-updated",
                ListEventTypeName.SetBio => "set-bio",
                ListEventTypeName.SetName => "set-name",
                ListEventTypeName.SetProfiles => "set-profiles",
                ListEventTypeName.SetScale => "set-scale",
                ListEventTypeName.SharedEnvVariableCreate => "shared-env-variable-create",
                ListEventTypeName.SharedEnvVariableDelete => "shared-env-variable-delete",
                ListEventTypeName.SharedEnvVariableRead => "shared-env-variable-read",
                ListEventTypeName.SharedEnvVariableRepoLink => "shared-env-variable-repo-link",
                ListEventTypeName.SharedEnvVariableRepoUnlink => "shared-env-variable-repo-unlink",
                ListEventTypeName.SharedEnvVariableUpdate => "shared-env-variable-update",
                ListEventTypeName.ShowIpAddresses => "show-ip-addresses",
                ListEventTypeName.Signup => "signup",
                ListEventTypeName.SignupViaBitbucket => "signup-via-bitbucket",
                ListEventTypeName.SignupViaGithub => "signup-via-github",
                ListEventTypeName.SignupViaGitlab => "signup-via-gitlab",
                ListEventTypeName.SpeedInsightsSettingsUpdated => "speed-insights-settings-updated",
                ListEventTypeName.SpendCreated => "spend-created",
                ListEventTypeName.SpendDeleted => "spend-deleted",
                ListEventTypeName.SpendUpdated => "spend-updated",
                ListEventTypeName.SsoLogin => "sso-login",
                ListEventTypeName.StartupTermsAccepted => "startup-terms-accepted",
                ListEventTypeName.StorageAcceptTos => "storage-accept-tos",
                ListEventTypeName.StorageAccessTokenSet => "storage-access-token-set",
                ListEventTypeName.StorageAccessedDataBrowser => "storage-accessed-data-browser",
                ListEventTypeName.StorageConnectProject => "storage-connect-project",
                ListEventTypeName.StorageCreate => "storage-create",
                ListEventTypeName.StorageDelete => "storage-delete",
                ListEventTypeName.StorageDisconnectProject => "storage-disconnect-project",
                ListEventTypeName.StorageDisconnectProjects => "storage-disconnect-projects",
                ListEventTypeName.StorageInactiveStoreDeleted => "storage-inactive-store-deleted",
                ListEventTypeName.StorageResetCredentials => "storage-reset-credentials",
                ListEventTypeName.StorageResourceReplCommand => "storage-resource-repl-command",
                ListEventTypeName.StorageSetLocked => "storage-set-locked",
                ListEventTypeName.StorageTransferInSuccess => "storage-transfer-in-success",
                ListEventTypeName.StorageTransferOutSuccess => "storage-transfer-out-success",
                ListEventTypeName.StorageTransferRequestCreated => "storage-transfer-request-created",
                ListEventTypeName.StorageUpdate => "storage-update",
                ListEventTypeName.StorageUpdateProjectConnection => "storage-update-project-connection",
                ListEventTypeName.StorageUpgradeProjectConnectionToOidc => "storage-upgrade-project-connection-to-oidc",
                ListEventTypeName.StorageViewSecret => "storage-view-secret",
                ListEventTypeName.StrictConnectors => "strict-connectors",
                ListEventTypeName.StrictDeploymentProtectionSettings => "strict-deployment-protection-settings",
                ListEventTypeName.StrictPasswordProtectionSettings => "strict-password-protection-settings",
                ListEventTypeName.StrictShareableLinks => "strict-shareable-links",
                ListEventTypeName.SubscriptionCreated => "subscription-created",
                ListEventTypeName.SubscriptionProductAdded => "subscription-product-added",
                ListEventTypeName.SubscriptionProductRemoved => "subscription-product-removed",
                ListEventTypeName.SubscriptionUpdated => "subscription-updated",
                ListEventTypeName.SupportSessionCreated => "support-session-created",
                ListEventTypeName.Team => "team",
                ListEventTypeName.TeamAgentBillingMigrationDecisionChanged => "team-agent-billing-migration-decision-changed",
                ListEventTypeName.TeamAvatarUpdate => "team-avatar-update",
                ListEventTypeName.TeamCollaborationSettingsUpdated => "team-collaboration-settings-updated",
                ListEventTypeName.TeamDataCacheUserDisabledUpdated => "team-data-cache-user-disabled-updated",
                ListEventTypeName.TeamDefaultBuildMachineUpdated => "team-default-build-machine-updated",
                ListEventTypeName.TeamDefaultPassportUpdated => "team-default-passport-updated",
                ListEventTypeName.TeamDelete => "team-delete",
                ListEventTypeName.TeamDeploymentPolicyUpdated => "team-deployment-policy-updated",
                ListEventTypeName.TeamDeploymentStorageHighRetentionOptIn => "team-deployment-storage-high-retention-opt-in",
                ListEventTypeName.TeamDeploymentStorageRetentionOptOut => "team-deployment-storage-retention-opt-out",
                ListEventTypeName.TeamDomainVerificationCreated => "team-domain-verification-created",
                ListEventTypeName.TeamDomainVerificationDeleted => "team-domain-verification-deleted",
                ListEventTypeName.TeamDomainVerificationVerified => "team-domain-verification-verified",
                ListEventTypeName.TeamEmailDomainUpdate => "team-email-domain-update",
                ListEventTypeName.TeamEmuUpdated => "team-emu-updated",
                ListEventTypeName.TeamEndedTrial => "team-ended-trial",
                ListEventTypeName.TeamFirewallConfigModified => "team-firewall-config-modified",
                ListEventTypeName.TeamFirewallConfigPromoted => "team-firewall-config-promoted",
                ListEventTypeName.TeamGitRepositoryDispatchEventsToggled => "team-git-repository-dispatch-events-toggled",
                ListEventTypeName.TeamGitRequireVerifiedCommitsToggled => "team-git-require-verified-commits-toggled",
                ListEventTypeName.TeamInviteBulkDelete => "team-invite-bulk-delete",
                ListEventTypeName.TeamInviteCodeReset => "team-invite-code-reset",
                ListEventTypeName.TeamInviteLinkCreated => "team-invite-link-created",
                ListEventTypeName.TeamInviteLinkDeleted => "team-invite-link-deleted",
                ListEventTypeName.TeamIpBlockingRulesCreated => "team-ip-blocking-rules-created",
                ListEventTypeName.TeamIpBlockingRulesRemoved => "team-ip-blocking-rules-removed",
                ListEventTypeName.TeamMemberAdd => "team-member-add",
                ListEventTypeName.TeamMemberConfirmRequest => "team-member-confirm-request",
                ListEventTypeName.TeamMemberDeclineRequest => "team-member-decline-request",
                ListEventTypeName.TeamMemberDelete => "team-member-delete",
                ListEventTypeName.TeamMemberEntitlementAdded => "team-member-entitlement-added",
                ListEventTypeName.TeamMemberEntitlementCanceled => "team-member-entitlement-canceled",
                ListEventTypeName.TeamMemberEntitlementReactivated => "team-member-entitlement-reactivated",
                ListEventTypeName.TeamMemberEntitlementRemoved => "team-member-entitlement-removed",
                ListEventTypeName.TeamMemberJoin => "team-member-join",
                ListEventTypeName.TeamMemberLeave => "team-member-leave",
                ListEventTypeName.TeamMemberRequestAccess => "team-member-request-access",
                ListEventTypeName.TeamMemberRoleUpdate => "team-member-role-update",
                ListEventTypeName.TeamMemberSsoAuthorizationAttempt => "team-member-sso-authorization-attempt",
                ListEventTypeName.TeamMfaEnforcementUpdated => "team-mfa-enforcement-updated",
                ListEventTypeName.TeamNameUpdate => "team-name-update",
                ListEventTypeName.TeamPaidInvoice => "team-paid-invoice",
                ListEventTypeName.TeamProgramEnrollmentChanged => "team-program-enrollment-changed",
                ListEventTypeName.TeamRemoteCachingPurge => "team-remote-caching-purge",
                ListEventTypeName.TeamRemoteCachingUpdate => "team-remote-caching-update",
                ListEventTypeName.TeamRuntimeCacheUpdated => "team-runtime-cache-updated",
                ListEventTypeName.TeamSamlEnforced => "team-saml-enforced",
                ListEventTypeName.TeamSamlRoles => "team-saml-roles",
                ListEventTypeName.TeamSlugUpdate => "team-slug-update",
                ListEventTypeName.TeamTokensInvalidated => "team-tokens-invalidated",
                ListEventTypeName.TracingConfigured => "tracing-configured",
                ListEventTypeName.TracingDisabled => "tracing-disabled",
                ListEventTypeName.TracingPaused => "tracing-paused",
                ListEventTypeName.TracingResumed => "tracing-resumed",
                ListEventTypeName.UnlinkLoginConnection => "unlink-login-connection",
                ListEventTypeName.UpdateAccountFlowDismissed => "update-account-flow-dismissed",
                ListEventTypeName.UpdateAccountFlowTriggered => "update-account-flow-triggered",
                ListEventTypeName.UserAutoBlockConfigured => "user-auto-block-configured",
                ListEventTypeName.UserBlocked => "user-blocked",
                ListEventTypeName.UserDelete => "user-delete",
                ListEventTypeName.UserDeleteRequested => "user-delete-requested",
                ListEventTypeName.UserEmuAccountArchived => "user-emu-account-archived",
                ListEventTypeName.UserEmuAccountDeleted => "user-emu-account-deleted",
                ListEventTypeName.UserEmuAccountRecovered => "user-emu-account-recovered",
                ListEventTypeName.UserEmuAccountUpdateOptedIn => "user-emu-account-update-opted-in",
                ListEventTypeName.UserEmuAccountUpdateOptedOut => "user-emu-account-update-opted-out",
                ListEventTypeName.UserEmuRecoveryEmailSent => "user-emu-recovery-email-sent",
                ListEventTypeName.UserEmuRecoveryInitiated => "user-emu-recovery-initiated",
                ListEventTypeName.UserEmuToggled => "user-emu-toggled",
                ListEventTypeName.UserLandingPageUpdated => "user-landing-page-updated",
                ListEventTypeName.UserMfaChallengeFailed => "user-mfa-challenge-failed",
                ListEventTypeName.UserMfaChallengeInitiated => "user-mfa-challenge-initiated",
                ListEventTypeName.UserMfaChallengeVerified => "user-mfa-challenge-verified",
                ListEventTypeName.UserMfaChangeFailed => "user-mfa-change-failed",
                ListEventTypeName.UserMfaConfigurationUpdated => "user-mfa-configuration-updated",
                ListEventTypeName.UserMfaRecoveryCodeUsed => "user-mfa-recovery-code-used",
                ListEventTypeName.UserMfaRecoveryCodesRegenerated => "user-mfa-recovery-codes-regenerated",
                ListEventTypeName.UserMfaRemoved => "user-mfa-removed",
                ListEventTypeName.UserMfaSetupSkipped => "user-mfa-setup-skipped",
                ListEventTypeName.UserMfaTotpVerificationStarted => "user-mfa-totp-verification-started",
                ListEventTypeName.UserMfaTotpVerified => "user-mfa-totp-verified",
                ListEventTypeName.UserPhoneRemoved => "user-phone-removed",
                ListEventTypeName.UserPhoneUpdated => "user-phone-updated",
                ListEventTypeName.UserPrimaryEmailUpdated => "user-primary-email-updated",
                ListEventTypeName.UserProviderEmailClaimEvaluated => "user-provider-email-claim-evaluated",
                ListEventTypeName.UserSudoModeRemoved => "user-sudo-mode-removed",
                ListEventTypeName.UserTokenCreated => "user-token-created",
                ListEventTypeName.UserTokenDeleted => "user-token-deleted",
                ListEventTypeName.UserTokensDeleted => "user-tokens-deleted",
                ListEventTypeName.UserUnblocked => "user-unblocked",
                ListEventTypeName.Username => "username",
                ListEventTypeName.V0ChatAiUsage => "v0-chat-ai-usage",
                ListEventTypeName.V0ChatCreated => "v0-chat-created",
                ListEventTypeName.V0ChatMessageSent => "v0-chat-message-sent",
                ListEventTypeName.V0MigrationPaymentConfirmed => "v0-migration-payment-confirmed",
                ListEventTypeName.V0MigrationSubscriptionCompleted => "v0-migration-subscription-completed",
                ListEventTypeName.V0SharedPoolCreditLimitDefaultUpdated => "v0-shared-pool-credit-limit-default-updated",
                ListEventTypeName.V0SharedPoolCreditLimitUpdated => "v0-shared-pool-credit-limit-updated",
                ListEventTypeName.VcrImageDeleted => "vcr-image-deleted",
                ListEventTypeName.VcrImagePulled => "vcr-image-pulled",
                ListEventTypeName.VcrImagePushed => "vcr-image-pushed",
                ListEventTypeName.VcrRepositoryCreated => "vcr-repository-created",
                ListEventTypeName.VcrRepositoryDeleted => "vcr-repository-deleted",
                ListEventTypeName.VcrRepositoryPermissionAdded => "vcr-repository-permission-added",
                ListEventTypeName.VcrRepositoryPermissionRemoved => "vcr-repository-permission-removed",
                ListEventTypeName.VcrRepositoryPermissionsCleared => "vcr-repository-permissions-cleared",
                ListEventTypeName.VcrRepositoryVisibilityChanged => "vcr-repository-visibility-changed",
                ListEventTypeName.VercelAgentElevatedPermissionsApproved => "vercel-agent-elevated-permissions-approved",
                ListEventTypeName.VercelAgentElevatedPermissionsClosed => "vercel-agent-elevated-permissions-closed",
                ListEventTypeName.VercelAgentElevatedPermissionsDenied => "vercel-agent-elevated-permissions-denied",
                ListEventTypeName.VercelAgentElevatedPermissionsRequested => "vercel-agent-elevated-permissions-requested",
                ListEventTypeName.VercelAgentSecurityFindingClosed => "vercel-agent-security-finding-closed",
                ListEventTypeName.VercelAgentSecurityFindingCreated => "vercel-agent-security-finding-created",
                ListEventTypeName.VercelAgentSecurityFindingDismissed => "vercel-agent-security-finding-dismissed",
                ListEventTypeName.VercelAgentSecurityFindingFixApplied => "vercel-agent-security-finding-fix-applied",
                ListEventTypeName.VercelAgentSecurityFindingReopened => "vercel-agent-security-finding-reopened",
                ListEventTypeName.VercelAgentSecurityFindingResolved => "vercel-agent-security-finding-resolved",
                ListEventTypeName.VercelAgentSecurityReviewPolicyDeleted => "vercel-agent-security-review-policy-deleted",
                ListEventTypeName.VercelAgentSecurityReviewPolicyUpdated => "vercel-agent-security-review-policy-updated",
                ListEventTypeName.VercelAgentSessionCreated => "vercel-agent-session-created",
                ListEventTypeName.VercelAgentTeamTrialCreditsApplied => "vercel-agent-team-trial-credits-applied",
                ListEventTypeName.VercelAppInstallationRequestDismissed => "vercel-app-installation-request-dismissed",
                ListEventTypeName.VercelAppInstallationRequested => "vercel-app-installation-requested",
                ListEventTypeName.VercelAppInstallationUpdated => "vercel-app-installation-updated",
                ListEventTypeName.VercelAppInstalled => "vercel-app-installed",
                ListEventTypeName.VercelAppTokensRevoked => "vercel-app-tokens-revoked",
                ListEventTypeName.VercelAppUninstalled => "vercel-app-uninstalled",
                ListEventTypeName.VercelCiRepositoryGithubRunnersUpdated => "vercel-ci-repository-github-runners-updated",
                ListEventTypeName.VercelCiRepositorySettingsUpdated => "vercel-ci-repository-settings-updated",
                ListEventTypeName.VercelCiRunApproved => "vercel-ci-run-approved",
                ListEventTypeName.VercelCiRunCanceled => "vercel-ci-run-canceled",
                ListEventTypeName.VercelCiTaskAnalysisCreated => "vercel-ci-task-analysis-created",
                ListEventTypeName.VercelPostgresConnectionLimitChanged => "vercel-postgres-connection-limit-changed",
                ListEventTypeName.VercelPostgresDatabaseCreated => "vercel-postgres-database-created",
                ListEventTypeName.VercelPostgresDatabaseDeleted => "vercel-postgres-database-deleted",
                ListEventTypeName.VercelPostgresDatabaseTokenCreated => "vercel-postgres-database-token-created",
                ListEventTypeName.VercelPostgresPoolTierChanged => "vercel-postgres-pool-tier-changed",
                ListEventTypeName.VercelPostgresSqlQueryExecuted => "vercel-postgres-sql-query-executed",
                ListEventTypeName.VercelToolbar => "vercel-toolbar",
                ListEventTypeName.VpcPeeringConnectionAccepted => "vpc-peering-connection-accepted",
                ListEventTypeName.VpcPeeringConnectionDeleted => "vpc-peering-connection-deleted",
                ListEventTypeName.VpcPeeringConnectionRejected => "vpc-peering-connection-rejected",
                ListEventTypeName.VpcPeeringConnectionUpdated => "vpc-peering-connection-updated",
                ListEventTypeName.VulnerabilityBannerDismissed => "vulnerability-banner-dismissed",
                ListEventTypeName.WebAnalyticsSummarySubscriptionUpdated => "web-analytics-summary-subscription-updated",
                ListEventTypeName.WebAnalyticsTierUpdated => "web-analytics-tier-updated",
                ListEventTypeName.WebhookCreated => "webhook-created",
                ListEventTypeName.WebhookDeleted => "webhook-deleted",
                ListEventTypeName.WebhookUpdated => "webhook-updated",
                ListEventTypeName.WorkflowDeploymentKeyAccessed => "workflow-deployment-key-accessed",
                ListEventTypeName.WorkflowRunReenqueued => "workflow-run-reenqueued",
                ListEventTypeName.XaaUpdated => "xaa-updated",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ListEventTypeName? ToEnum(string value)
        {
            return value switch
            {
                "access-group-created" => ListEventTypeName.AccessGroupCreated,
                "access-group-deleted" => ListEventTypeName.AccessGroupDeleted,
                "access-group-project-updated" => ListEventTypeName.AccessGroupProjectUpdated,
                "access-group-updated" => ListEventTypeName.AccessGroupUpdated,
                "access-group-user-added" => ListEventTypeName.AccessGroupUserAdded,
                "access-group-user-removed" => ListEventTypeName.AccessGroupUserRemoved,
                "admin-agentic-provisioning-account-unlinked" => ListEventTypeName.AdminAgenticProvisioningAccountUnlinked,
                "admin-observability-disabled" => ListEventTypeName.AdminObservabilityDisabled,
                "admin-plan-updated" => ListEventTypeName.AdminPlanUpdated,
                "admin-preview-deployment-suffix-clear" => ListEventTypeName.AdminPreviewDeploymentSuffixClear,
                "admin-project-transfer-request-canceled" => ListEventTypeName.AdminProjectTransferRequestCanceled,
                "admin-saml-idp-material-deleted" => ListEventTypeName.AdminSamlIdpMaterialDeleted,
                "admin-saml-idp-material-set" => ListEventTypeName.AdminSamlIdpMaterialSet,
                "admin-saml-login-provider-changed" => ListEventTypeName.AdminSamlLoginProviderChanged,
                "admin-saml-sp-signing-key-created" => ListEventTypeName.AdminSamlSpSigningKeyCreated,
                "admin-saml-sp-signing-key-updated" => ListEventTypeName.AdminSamlSpSigningKeyUpdated,
                "admin-secondary-email-added" => ListEventTypeName.AdminSecondaryEmailAdded,
                "admin-secondary-email-removed" => ListEventTypeName.AdminSecondaryEmailRemoved,
                "admin-team-name-update" => ListEventTypeName.AdminTeamNameUpdate,
                "admin-team-slug-update" => ListEventTypeName.AdminTeamSlugUpdate,
                "admin-user-delete" => ListEventTypeName.AdminUserDelete,
                "admin-user-primary-email-updated" => ListEventTypeName.AdminUserPrimaryEmailUpdated,
                "admin-username-updated" => ListEventTypeName.AdminUsernameUpdated,
                "agentic-provisioning-account-blocked" => ListEventTypeName.AgenticProvisioningAccountBlocked,
                "agentic-provisioning-account-linked" => ListEventTypeName.AgenticProvisioningAccountLinked,
                "agentic-provisioning-account-relinked" => ListEventTypeName.AgenticProvisioningAccountRelinked,
                "agentic-provisioning-account-unlinked" => ListEventTypeName.AgenticProvisioningAccountUnlinked,
                "agentic-provisioning-credentials-rotated" => ListEventTypeName.AgenticProvisioningCredentialsRotated,
                "agentic-provisioning-plan-changed" => ListEventTypeName.AgenticProvisioningPlanChanged,
                "agentic-provisioning-team-created" => ListEventTypeName.AgenticProvisioningTeamCreated,
                "ai-agent-usage-billing" => ListEventTypeName.AiAgentUsageBilling,
                "ai-agent-usage-billing-consent" => ListEventTypeName.AiAgentUsageBillingConsent,
                "ai-alert-investigation" => ListEventTypeName.AiAlertInvestigation,
                "ai-code-review" => ListEventTypeName.AiCodeReview,
                "ai-code-review-scope" => ListEventTypeName.AiCodeReviewScope,
                "ai-gateway-access-policy-created" => ListEventTypeName.AiGatewayAccessPolicyCreated,
                "ai-gateway-access-policy-deleted" => ListEventTypeName.AiGatewayAccessPolicyDeleted,
                "ai-gateway-access-policy-member-added" => ListEventTypeName.AiGatewayAccessPolicyMemberAdded,
                "ai-gateway-access-policy-member-removed" => ListEventTypeName.AiGatewayAccessPolicyMemberRemoved,
                "ai-gateway-access-policy-updated" => ListEventTypeName.AiGatewayAccessPolicyUpdated,
                "ai-gateway-ai-tracing-retention-updated" => ListEventTypeName.AiGatewayAiTracingRetentionUpdated,
                "ai-gateway-api-key-created" => ListEventTypeName.AiGatewayApiKeyCreated,
                "ai-gateway-api-key-deleted" => ListEventTypeName.AiGatewayApiKeyDeleted,
                "ai-gateway-api-key-quota-updated" => ListEventTypeName.AiGatewayApiKeyQuotaUpdated,
                "ai-gateway-auto-reload-updated" => ListEventTypeName.AiGatewayAutoReloadUpdated,
                "ai-gateway-auto-router-created" => ListEventTypeName.AiGatewayAutoRouterCreated,
                "ai-gateway-auto-router-deleted" => ListEventTypeName.AiGatewayAutoRouterDeleted,
                "ai-gateway-auto-router-updated" => ListEventTypeName.AiGatewayAutoRouterUpdated,
                "ai-gateway-budget-default-updated" => ListEventTypeName.AiGatewayBudgetDefaultUpdated,
                "ai-gateway-byok-credential-created" => ListEventTypeName.AiGatewayByokCredentialCreated,
                "ai-gateway-byok-credential-deleted" => ListEventTypeName.AiGatewayByokCredentialDeleted,
                "ai-gateway-byok-credential-updated" => ListEventTypeName.AiGatewayByokCredentialUpdated,
                "ai-gateway-byok-model-mappings-updated" => ListEventTypeName.AiGatewayByokModelMappingsUpdated,
                "ai-gateway-credits-purchased" => ListEventTypeName.AiGatewayCreditsPurchased,
                "ai-gateway-guardrails-updated" => ListEventTypeName.AiGatewayGuardrailsUpdated,
                "ai-gateway-headquarters-updated" => ListEventTypeName.AiGatewayHeadquartersUpdated,
                "ai-gateway-hipaa-compliance-toggled" => ListEventTypeName.AiGatewayHipaaComplianceToggled,
                "ai-gateway-inference-hooks-consent-given" => ListEventTypeName.AiGatewayInferenceHooksConsentGiven,
                "ai-gateway-inference-hooks-endpoint-updated" => ListEventTypeName.AiGatewayInferenceHooksEndpointUpdated,
                "ai-gateway-inference-hooks-headers-cleared" => ListEventTypeName.AiGatewayInferenceHooksHeadersCleared,
                "ai-gateway-inference-hooks-headers-updated" => ListEventTypeName.AiGatewayInferenceHooksHeadersUpdated,
                "ai-gateway-inference-hooks-option-changed" => ListEventTypeName.AiGatewayInferenceHooksOptionChanged,
                "ai-gateway-inference-hooks-previous-signing-secret-retired" => ListEventTypeName.AiGatewayInferenceHooksPreviousSigningSecretRetired,
                "ai-gateway-inference-hooks-removed" => ListEventTypeName.AiGatewayInferenceHooksRemoved,
                "ai-gateway-inference-hooks-settings-updated" => ListEventTypeName.AiGatewayInferenceHooksSettingsUpdated,
                "ai-gateway-inference-hooks-signing-secret-created" => ListEventTypeName.AiGatewayInferenceHooksSigningSecretCreated,
                "ai-gateway-inference-hooks-signing-secret-rotated" => ListEventTypeName.AiGatewayInferenceHooksSigningSecretRotated,
                "ai-gateway-inference-hooks-toggled" => ListEventTypeName.AiGatewayInferenceHooksToggled,
                "ai-gateway-inference-regions-updated" => ListEventTypeName.AiGatewayInferenceRegionsUpdated,
                "ai-gateway-member-budget-changes" => ListEventTypeName.AiGatewayMemberBudgetChanges,
                "ai-gateway-model-allowlist-models-updated" => ListEventTypeName.AiGatewayModelAllowlistModelsUpdated,
                "ai-gateway-model-allowlist-toggled" => ListEventTypeName.AiGatewayModelAllowlistToggled,
                "ai-gateway-model-catalog-alert-settings-updated" => ListEventTypeName.AiGatewayModelCatalogAlertSettingsUpdated,
                "ai-gateway-policy-override-updated" => ListEventTypeName.AiGatewayPolicyOverrideUpdated,
                "ai-gateway-private-model-created" => ListEventTypeName.AiGatewayPrivateModelCreated,
                "ai-gateway-private-model-deleted" => ListEventTypeName.AiGatewayPrivateModelDeleted,
                "ai-gateway-private-model-updated" => ListEventTypeName.AiGatewayPrivateModelUpdated,
                "ai-gateway-private-provider-created" => ListEventTypeName.AiGatewayPrivateProviderCreated,
                "ai-gateway-private-provider-deleted" => ListEventTypeName.AiGatewayPrivateProviderDeleted,
                "ai-gateway-private-provider-updated" => ListEventTypeName.AiGatewayPrivateProviderUpdated,
                "ai-gateway-prompt-training-opt-out-toggled" => ListEventTypeName.AiGatewayPromptTrainingOptOutToggled,
                "ai-gateway-provider-allowlist-providers-updated" => ListEventTypeName.AiGatewayProviderAllowlistProvidersUpdated,
                "ai-gateway-provider-allowlist-toggled" => ListEventTypeName.AiGatewayProviderAllowlistToggled,
                "ai-gateway-router-archived" => ListEventTypeName.AiGatewayRouterArchived,
                "ai-gateway-router-created" => ListEventTypeName.AiGatewayRouterCreated,
                "ai-gateway-router-deleted" => ListEventTypeName.AiGatewayRouterDeleted,
                "ai-gateway-router-restored" => ListEventTypeName.AiGatewayRouterRestored,
                "ai-gateway-router-updated" => ListEventTypeName.AiGatewayRouterUpdated,
                "ai-gateway-rule-created" => ListEventTypeName.AiGatewayRuleCreated,
                "ai-gateway-rule-deleted" => ListEventTypeName.AiGatewayRuleDeleted,
                "ai-gateway-rule-updated" => ListEventTypeName.AiGatewayRuleUpdated,
                "ai-gateway-scope-budget-updated" => ListEventTypeName.AiGatewayScopeBudgetUpdated,
                "ai-gateway-system-credential-fallback-opt-out-toggled" => ListEventTypeName.AiGatewaySystemCredentialFallbackOptOutToggled,
                "ai-gateway-transcripts-default-disabled" => ListEventTypeName.AiGatewayTranscriptsDefaultDisabled,
                "ai-gateway-transcripts-default-enabled" => ListEventTypeName.AiGatewayTranscriptsDefaultEnabled,
                "ai-gateway-transcripts-disabled" => ListEventTypeName.AiGatewayTranscriptsDisabled,
                "ai-gateway-transcripts-enabled" => ListEventTypeName.AiGatewayTranscriptsEnabled,
                "ai-gateway-transcripts-retention-updated" => ListEventTypeName.AiGatewayTranscriptsRetentionUpdated,
                "ai-gateway-virtual-model-config-archived" => ListEventTypeName.AiGatewayVirtualModelConfigArchived,
                "ai-gateway-virtual-model-config-created" => ListEventTypeName.AiGatewayVirtualModelConfigCreated,
                "ai-gateway-virtual-model-config-deleted" => ListEventTypeName.AiGatewayVirtualModelConfigDeleted,
                "ai-gateway-virtual-model-config-restored" => ListEventTypeName.AiGatewayVirtualModelConfigRestored,
                "ai-gateway-virtual-model-config-updated" => ListEventTypeName.AiGatewayVirtualModelConfigUpdated,
                "ai-gateway-zero-data-retention-toggled" => ListEventTypeName.AiGatewayZeroDataRetentionToggled,
                "ai-omniagent" => ListEventTypeName.AiOmniagent,
                "ai-security-review" => ListEventTypeName.AiSecurityReview,
                "ai-verification" => ListEventTypeName.AiVerification,
                "alert-group-acknowledged" => ListEventTypeName.AlertGroupAcknowledged,
                "alert-group-detected" => ListEventTypeName.AlertGroupDetected,
                "alert-group-investigation-completed" => ListEventTypeName.AlertGroupInvestigationCompleted,
                "alert-group-investigation-requested" => ListEventTypeName.AlertGroupInvestigationRequested,
                "alert-group-mute-updated" => ListEventTypeName.AlertGroupMuteUpdated,
                "alert-group-muted" => ListEventTypeName.AlertGroupMuted,
                "alert-group-published" => ListEventTypeName.AlertGroupPublished,
                "alert-group-unacknowledged" => ListEventTypeName.AlertGroupUnacknowledged,
                "alert-group-unmuted" => ListEventTypeName.AlertGroupUnmuted,
                "alert-investigation-project-allowlist-updated" => ListEventTypeName.AlertInvestigationProjectAllowlistUpdated,
                "alert-investigation-severity-scope-updated" => ListEventTypeName.AlertInvestigationSeverityScopeUpdated,
                "alert-resolved" => ListEventTypeName.AlertResolved,
                "alert-rule-created" => ListEventTypeName.AlertRuleCreated,
                "alert-rule-deleted" => ListEventTypeName.AlertRuleDeleted,
                "alert-rule-updated" => ListEventTypeName.AlertRuleUpdated,
                "alias" => ListEventTypeName.Alias,
                "alias-chown" => ListEventTypeName.AliasChown,
                "alias-delete" => ListEventTypeName.AliasDelete,
                "alias-invite-created" => ListEventTypeName.AliasInviteCreated,
                "alias-invite-joined" => ListEventTypeName.AliasInviteJoined,
                "alias-invite-revoked" => ListEventTypeName.AliasInviteRevoked,
                "alias-protection-bypass-created" => ListEventTypeName.AliasProtectionBypassCreated,
                "alias-protection-bypass-exception" => ListEventTypeName.AliasProtectionBypassException,
                "alias-protection-bypass-read" => ListEventTypeName.AliasProtectionBypassRead,
                "alias-protection-bypass-regenerated" => ListEventTypeName.AliasProtectionBypassRegenerated,
                "alias-protection-bypass-revoked" => ListEventTypeName.AliasProtectionBypassRevoked,
                "alias-system" => ListEventTypeName.AliasSystem,
                "alias-user-scoped-access-denied" => ListEventTypeName.AliasUserScopedAccessDenied,
                "alias-user-scoped-access-granted" => ListEventTypeName.AliasUserScopedAccessGranted,
                "alias-user-scoped-access-requested" => ListEventTypeName.AliasUserScopedAccessRequested,
                "alias-user-scoped-access-revoked" => ListEventTypeName.AliasUserScopedAccessRevoked,
                "aliases-assigned" => ListEventTypeName.AliasesAssigned,
                "api-key-updated" => ListEventTypeName.ApiKeyUpdated,
                "attack-mode-disabled" => ListEventTypeName.AttackModeDisabled,
                "attack-mode-enabled" => ListEventTypeName.AttackModeEnabled,
                "audit-log-export-downloaded" => ListEventTypeName.AuditLogExportDownloaded,
                "audit-log-export-requested" => ListEventTypeName.AuditLogExportRequested,
                "authorization-session-created" => ListEventTypeName.AuthorizationSessionCreated,
                "authorization-session-revoked" => ListEventTypeName.AuthorizationSessionRevoked,
                "authorize-git-deployment" => ListEventTypeName.AuthorizeGitDeployment,
                "auto-expose-system-envs" => ListEventTypeName.AutoExposeSystemEnvs,
                "automation-approval-changed" => ListEventTypeName.AutomationApprovalChanged,
                "avatar" => ListEventTypeName.Avatar,
                "billing-settings-updated" => ListEventTypeName.BillingSettingsUpdated,
                "bulk-redirects-settings-updated" => ListEventTypeName.BulkRedirectsSettingsUpdated,
                "bulk-redirects-version-promoted" => ListEventTypeName.BulkRedirectsVersionPromoted,
                "bulk-redirects-version-restored" => ListEventTypeName.BulkRedirectsVersionRestored,
                "cert" => ListEventTypeName.Cert,
                "cert-autorenew" => ListEventTypeName.CertAutorenew,
                "cert-chown" => ListEventTypeName.CertChown,
                "cert-clone" => ListEventTypeName.CertClone,
                "cert-delete" => ListEventTypeName.CertDelete,
                "cert-renew" => ListEventTypeName.CertRenew,
                "cert-replace" => ListEventTypeName.CertReplace,
                "cert-system-create" => ListEventTypeName.CertSystemCreate,
                "code-owners-assume-owners" => ListEventTypeName.CodeOwnersAssumeOwners,
                "code-owners-config-updated" => ListEventTypeName.CodeOwnersConfigUpdated,
                "compliance-document-downloaded" => ListEventTypeName.ComplianceDocumentDownloaded,
                "compliance-document-previewed" => ListEventTypeName.ComplianceDocumentPreviewed,
                "compliance-documents-bulk-downloaded" => ListEventTypeName.ComplianceDocumentsBulkDownloaded,
                "concurrent-builds-update" => ListEventTypeName.ConcurrentBuildsUpdate,
                "connect-approve-connector-request" => ListEventTypeName.ConnectApproveConnectorRequest,
                "connect-attach-project" => ListEventTypeName.ConnectAttachProject,
                "connect-bitbucket" => ListEventTypeName.ConnectBitbucket,
                "connect-bitbucket-app" => ListEventTypeName.ConnectBitbucketApp,
                "connect-branding-updated" => ListEventTypeName.ConnectBrandingUpdated,
                "connect-cancel-mcp-event-subscription" => ListEventTypeName.ConnectCancelMcpEventSubscription,
                "connect-configuration-created" => ListEventTypeName.ConnectConfigurationCreated,
                "connect-configuration-deleted" => ListEventTypeName.ConnectConfigurationDeleted,
                "connect-configuration-link-updated" => ListEventTypeName.ConnectConfigurationLinkUpdated,
                "connect-configuration-linked" => ListEventTypeName.ConnectConfigurationLinked,
                "connect-configuration-unlinked" => ListEventTypeName.ConnectConfigurationUnlinked,
                "connect-configuration-updated" => ListEventTypeName.ConnectConfigurationUpdated,
                "connect-create-connector" => ListEventTypeName.ConnectCreateConnector,
                "connect-create-mcp-event-subscription" => ListEventTypeName.ConnectCreateMcpEventSubscription,
                "connect-delete-connector" => ListEventTypeName.ConnectDeleteConnector,
                "connect-delete-connector-request" => ListEventTypeName.ConnectDeleteConnectorRequest,
                "connect-delete-installation" => ListEventTypeName.ConnectDeleteInstallation,
                "connect-detach-project" => ListEventTypeName.ConnectDetachProject,
                "connect-github" => ListEventTypeName.ConnectGithub,
                "connect-github-custom-host" => ListEventTypeName.ConnectGithubCustomHost,
                "connect-github-limited" => ListEventTypeName.ConnectGithubLimited,
                "connect-gitlab" => ListEventTypeName.ConnectGitlab,
                "connect-gitlab-app" => ListEventTypeName.ConnectGitlabApp,
                "connect-import-tokens" => ListEventTypeName.ConnectImportTokens,
                "connect-provision-connector-request" => ListEventTypeName.ConnectProvisionConnectorRequest,
                "connect-reject-connector-request" => ListEventTypeName.ConnectRejectConnectorRequest,
                "connect-revoke-all-tokens" => ListEventTypeName.ConnectRevokeAllTokens,
                "connect-submit-connector-request" => ListEventTypeName.ConnectSubmitConnectorRequest,
                "connect-update-connector" => ListEventTypeName.ConnectUpdateConnector,
                "connect-update-connector-request" => ListEventTypeName.ConnectUpdateConnectorRequest,
                "connect-update-trigger-destinations" => ListEventTypeName.ConnectUpdateTriggerDestinations,
                "connect-upsert-installation" => ListEventTypeName.ConnectUpsertInstallation,
                "connect-withdraw-connector-request" => ListEventTypeName.ConnectWithdrawConnectorRequest,
                "custom-alert-created" => ListEventTypeName.CustomAlertCreated,
                "custom-alert-deleted" => ListEventTypeName.CustomAlertDeleted,
                "custom-alert-updated" => ListEventTypeName.CustomAlertUpdated,
                "custom-environments-settings-updated" => ListEventTypeName.CustomEnvironmentsSettingsUpdated,
                "custom-metric-metadata-deleted" => ListEventTypeName.CustomMetricMetadataDeleted,
                "custom-metric-metadata-updated" => ListEventTypeName.CustomMetricMetadataUpdated,
                "custom-suffix-clear" => ListEventTypeName.CustomSuffixClear,
                "custom-suffix-disable" => ListEventTypeName.CustomSuffixDisable,
                "custom-suffix-enable" => ListEventTypeName.CustomSuffixEnable,
                "custom-suffix-pending" => ListEventTypeName.CustomSuffixPending,
                "custom-suffix-ready" => ListEventTypeName.CustomSuffixReady,
                "default-password-protection" => ListEventTypeName.DefaultPasswordProtection,
                "default-sso-protection" => ListEventTypeName.DefaultSsoProtection,
                "deploy-hook-created" => ListEventTypeName.DeployHookCreated,
                "deploy-hook-deduped" => ListEventTypeName.DeployHookDeduped,
                "deploy-hook-deleted" => ListEventTypeName.DeployHookDeleted,
                "deploy-hook-processed" => ListEventTypeName.DeployHookProcessed,
                "deployment" => ListEventTypeName.Deployment,
                "deployment-check-created" => ListEventTypeName.DeploymentCheckCreated,
                "deployment-check-deleted" => ListEventTypeName.DeploymentCheckDeleted,
                "deployment-check-updated" => ListEventTypeName.DeploymentCheckUpdated,
                "deployment-chown" => ListEventTypeName.DeploymentChown,
                "deployment-creation-blocked" => ListEventTypeName.DeploymentCreationBlocked,
                "deployment-delete" => ListEventTypeName.DeploymentDelete,
                "deployment-policy-blocked" => ListEventTypeName.DeploymentPolicyBlocked,
                "deployment-protection-access-requests" => ListEventTypeName.DeploymentProtectionAccessRequests,
                "deployment-undeleted" => ListEventTypeName.DeploymentUndeleted,
                "disabled-integration-installation-removed" => ListEventTypeName.DisabledIntegrationInstallationRemoved,
                "disconnect-bitbucket-app" => ListEventTypeName.DisconnectBitbucketApp,
                "disconnect-entire" => ListEventTypeName.DisconnectEntire,
                "disconnect-entire-installation" => ListEventTypeName.DisconnectEntireInstallation,
                "disconnect-github" => ListEventTypeName.DisconnectGithub,
                "disconnect-github-custom-host" => ListEventTypeName.DisconnectGithubCustomHost,
                "disconnect-github-limited" => ListEventTypeName.DisconnectGithubLimited,
                "disconnect-gitlab-app" => ListEventTypeName.DisconnectGitlabApp,
                "dns-add" => ListEventTypeName.DnsAdd,
                "dns-delete" => ListEventTypeName.DnsDelete,
                "dns-record-internal" => ListEventTypeName.DnsRecordInternal,
                "dns-update" => ListEventTypeName.DnsUpdate,
                "dns-zonefile-import" => ListEventTypeName.DnsZonefileImport,
                "domain" => ListEventTypeName.Domain,
                "domain-buy" => ListEventTypeName.DomainBuy,
                "domain-cdn" => ListEventTypeName.DomainCdn,
                "domain-chown" => ListEventTypeName.DomainChown,
                "domain-custom-ns-change" => ListEventTypeName.DomainCustomNsChange,
                "domain-delegated" => ListEventTypeName.DomainDelegated,
                "domain-delete" => ListEventTypeName.DomainDelete,
                "domain-ech-change" => ListEventTypeName.DomainEchChange,
                "domain-move-in" => ListEventTypeName.DomainMoveIn,
                "domain-move-out" => ListEventTypeName.DomainMoveOut,
                "domain-move-out-request-sent" => ListEventTypeName.DomainMoveOutRequestSent,
                "domain-renew-change" => ListEventTypeName.DomainRenewChange,
                "domain-service-type-updated" => ListEventTypeName.DomainServiceTypeUpdated,
                "domain-transfer-in" => ListEventTypeName.DomainTransferIn,
                "domain-transfer-in-canceled" => ListEventTypeName.DomainTransferInCanceled,
                "domain-transfer-in-completed" => ListEventTypeName.DomainTransferInCompleted,
                "domain-zone-change" => ListEventTypeName.DomainZoneChange,
                "domain-zone-change-internal" => ListEventTypeName.DomainZoneChangeInternal,
                "drain-created" => ListEventTypeName.DrainCreated,
                "drain-deleted" => ListEventTypeName.DrainDeleted,
                "drain-disabled" => ListEventTypeName.DrainDisabled,
                "drain-enabled" => ListEventTypeName.DrainEnabled,
                "drain-updated" => ListEventTypeName.DrainUpdated,
                "drive-created" => ListEventTypeName.DriveCreated,
                "drive-deleted" => ListEventTypeName.DriveDeleted,
                "drive-snapshot-created" => ListEventTypeName.DriveSnapshotCreated,
                "drive-snapshot-deleted" => ListEventTypeName.DriveSnapshotDeleted,
                "edge-cache-dangerously-delete-by-src-images" => ListEventTypeName.EdgeCacheDangerouslyDeleteBySrcImages,
                "edge-cache-dangerously-delete-by-tags" => ListEventTypeName.EdgeCacheDangerouslyDeleteByTags,
                "edge-cache-dangerously-delete-immutable-static" => ListEventTypeName.EdgeCacheDangerouslyDeleteImmutableStatic,
                "edge-cache-invalidate-by-src-images" => ListEventTypeName.EdgeCacheInvalidateBySrcImages,
                "edge-cache-invalidate-by-tags" => ListEventTypeName.EdgeCacheInvalidateByTags,
                "edge-cache-purge-all" => ListEventTypeName.EdgeCachePurgeAll,
                "edge-cache-rollback-purge" => ListEventTypeName.EdgeCacheRollbackPurge,
                "edge-config-backup-restored" => ListEventTypeName.EdgeConfigBackupRestored,
                "edge-config-created" => ListEventTypeName.EdgeConfigCreated,
                "edge-config-deleted" => ListEventTypeName.EdgeConfigDeleted,
                "edge-config-items-updated" => ListEventTypeName.EdgeConfigItemsUpdated,
                "edge-config-schema-deleted" => ListEventTypeName.EdgeConfigSchemaDeleted,
                "edge-config-schema-updated" => ListEventTypeName.EdgeConfigSchemaUpdated,
                "edge-config-token-created" => ListEventTypeName.EdgeConfigTokenCreated,
                "edge-config-token-deleted" => ListEventTypeName.EdgeConfigTokenDeleted,
                "edge-config-transfer-in" => ListEventTypeName.EdgeConfigTransferIn,
                "edge-config-transfer-out" => ListEventTypeName.EdgeConfigTransferOut,
                "edge-config-updated" => ListEventTypeName.EdgeConfigUpdated,
                "email" => ListEventTypeName.Email,
                "email-notification-rule-removed" => ListEventTypeName.EmailNotificationRuleRemoved,
                "email-notification-rule-updated" => ListEventTypeName.EmailNotificationRuleUpdated,
                "emu-member-removed-unverified-domain" => ListEventTypeName.EmuMemberRemovedUnverifiedDomain,
                "enforce-disjunctive-production-secrets" => ListEventTypeName.EnforceDisjunctiveProductionSecrets,
                "enforce-sensitive-environment-variables" => ListEventTypeName.EnforceSensitiveEnvironmentVariables,
                "env-variable-add" => ListEventTypeName.EnvVariableAdd,
                "env-variable-delete" => ListEventTypeName.EnvVariableDelete,
                "env-variable-edit" => ListEventTypeName.EnvVariableEdit,
                "env-variable-masked" => ListEventTypeName.EnvVariableMasked,
                "env-variable-read" => ListEventTypeName.EnvVariableRead,
                "env-variable-read:cli:dev" => ListEventTypeName.EnvVariableRead_cli_dev,
                "env-variable-read:cli:env:add" => ListEventTypeName.EnvVariableRead_cli_env_add,
                "env-variable-read:cli:env:ls" => ListEventTypeName.EnvVariableRead_cli_env_ls,
                "env-variable-read:cli:env:pull" => ListEventTypeName.EnvVariableRead_cli_env_pull,
                "env-variable-read:cli:env:rm" => ListEventTypeName.EnvVariableRead_cli_env_rm,
                "env-variable-read:cli:pull" => ListEventTypeName.EnvVariableRead_cli_pull,
                "env-variable-read:unknown-source" => ListEventTypeName.EnvVariableRead_unknownSource,
                "env-variable-read:v0:env:pull" => ListEventTypeName.EnvVariableRead_v0_env_pull,
                "env-variable-rotated" => ListEventTypeName.EnvVariableRotated,
                "experiment-created" => ListEventTypeName.ExperimentCreated,
                "experiment-deleted" => ListEventTypeName.ExperimentDeleted,
                "experiment-transitioned" => ListEventTypeName.ExperimentTransitioned,
                "experiment-updated" => ListEventTypeName.ExperimentUpdated,
                "firewall-bypass-created" => ListEventTypeName.FirewallBypassCreated,
                "firewall-bypass-deleted" => ListEventTypeName.FirewallBypassDeleted,
                "firewall-conditional-bypass-created" => ListEventTypeName.FirewallConditionalBypassCreated,
                "firewall-conditional-bypass-deleted" => ListEventTypeName.FirewallConditionalBypassDeleted,
                "firewall-conditional-bypass-updated" => ListEventTypeName.FirewallConditionalBypassUpdated,
                "firewall-config-modified" => ListEventTypeName.FirewallConfigModified,
                "firewall-config-promoted" => ListEventTypeName.FirewallConfigPromoted,
                "firewall-config-removed" => ListEventTypeName.FirewallConfigRemoved,
                "firewall-managed-rulegroup-updated" => ListEventTypeName.FirewallManagedRulegroupUpdated,
                "firewall-managed-ruleset-updated" => ListEventTypeName.FirewallManagedRulesetUpdated,
                "flag" => ListEventTypeName.Flag,
                "flag-archived" => ListEventTypeName.FlagArchived,
                "flag-created" => ListEventTypeName.FlagCreated,
                "flag-deleted" => ListEventTypeName.FlagDeleted,
                "flag-unarchived" => ListEventTypeName.FlagUnarchived,
                "flag-updated" => ListEventTypeName.FlagUpdated,
                "flags-connection-created" => ListEventTypeName.FlagsConnectionCreated,
                "flags-connection-deleted" => ListEventTypeName.FlagsConnectionDeleted,
                "flags-explorer-subscription" => ListEventTypeName.FlagsExplorerSubscription,
                "flags-layer-created" => ListEventTypeName.FlagsLayerCreated,
                "flags-layer-deleted" => ListEventTypeName.FlagsLayerDeleted,
                "flags-layer-updated" => ListEventTypeName.FlagsLayerUpdated,
                "flags-overrides-signed" => ListEventTypeName.FlagsOverridesSigned,
                "flags-sdk-key" => ListEventTypeName.FlagsSdkKey,
                "flags-sdk-key-added" => ListEventTypeName.FlagsSdkKeyAdded,
                "flags-sdk-key-deleted" => ListEventTypeName.FlagsSdkKeyDeleted,
                "flags-sdk-key-read" => ListEventTypeName.FlagsSdkKeyRead,
                "flags-segment" => ListEventTypeName.FlagsSegment,
                "flags-settings" => ListEventTypeName.FlagsSettings,
                "flags-transferred" => ListEventTypeName.FlagsTransferred,
                "flat-rate-cdn-auto-upgrade-consent" => ListEventTypeName.FlatRateCdnAutoUpgradeConsent,
                "flat-rate-cdn-migration-opt-out" => ListEventTypeName.FlatRateCdnMigrationOptOut,
                "git-integration-repo-push" => ListEventTypeName.GitIntegrationRepoPush,
                "git-repository-claim-updated" => ListEventTypeName.GitRepositoryClaimUpdated,
                "git_account_integration_link_added" => ListEventTypeName.GitAccountIntegrationLinkAdded,
                "global-config-backup-restored" => ListEventTypeName.GlobalConfigBackupRestored,
                "global-config-created" => ListEventTypeName.GlobalConfigCreated,
                "global-config-deleted" => ListEventTypeName.GlobalConfigDeleted,
                "global-config-items-updated" => ListEventTypeName.GlobalConfigItemsUpdated,
                "global-config-schema-deleted" => ListEventTypeName.GlobalConfigSchemaDeleted,
                "global-config-schema-updated" => ListEventTypeName.GlobalConfigSchemaUpdated,
                "global-config-token-created" => ListEventTypeName.GlobalConfigTokenCreated,
                "global-config-token-deleted" => ListEventTypeName.GlobalConfigTokenDeleted,
                "global-config-transfer-in" => ListEventTypeName.GlobalConfigTransferIn,
                "global-config-transfer-out" => ListEventTypeName.GlobalConfigTransferOut,
                "global-config-updated" => ListEventTypeName.GlobalConfigUpdated,
                "instant-rollback-created" => ListEventTypeName.InstantRollbackCreated,
                "integration-access-token-settings-updated" => ListEventTypeName.IntegrationAccessTokenSettingsUpdated,
                "integration-configuration-credential-revoked" => ListEventTypeName.IntegrationConfigurationCredentialRevoked,
                "integration-configuration-credential-rotated" => ListEventTypeName.IntegrationConfigurationCredentialRotated,
                "integration-configuration-owner-changed" => ListEventTypeName.IntegrationConfigurationOwnerChanged,
                "integration-configuration-scope-change-confirmed" => ListEventTypeName.IntegrationConfigurationScopeChangeConfirmed,
                "integration-configuration-transfer-in-success" => ListEventTypeName.IntegrationConfigurationTransferInSuccess,
                "integration-configuration-transfer-out-success" => ListEventTypeName.IntegrationConfigurationTransferOutSuccess,
                "integration-configurations-disabled" => ListEventTypeName.IntegrationConfigurationsDisabled,
                "integration-installation-billing-plan-updated" => ListEventTypeName.IntegrationInstallationBillingPlanUpdated,
                "integration-installation-completed" => ListEventTypeName.IntegrationInstallationCompleted,
                "integration-installation-permission-updated" => ListEventTypeName.IntegrationInstallationPermissionUpdated,
                "integration-installation-removed" => ListEventTypeName.IntegrationInstallationRemoved,
                "integration-previous-secret-revoked" => ListEventTypeName.IntegrationPreviousSecretRevoked,
                "integration-resource-redis-command-executed" => ListEventTypeName.IntegrationResourceRedisCommandExecuted,
                "integration-resource-sql-query-executed" => ListEventTypeName.IntegrationResourceSqlQueryExecuted,
                "integration-resource-token-minted" => ListEventTypeName.IntegrationResourceTokenMinted,
                "integration-resource-token-rotation-policy-updated" => ListEventTypeName.IntegrationResourceTokenRotationPolicyUpdated,
                "integration-resource-token-signing-key-activated" => ListEventTypeName.IntegrationResourceTokenSigningKeyActivated,
                "integration-resource-token-signing-key-rotated" => ListEventTypeName.IntegrationResourceTokenSigningKeyRotated,
                "integration-scope-changed" => ListEventTypeName.IntegrationScopeChanged,
                "integration-secret-rotated" => ListEventTypeName.IntegrationSecretRotated,
                "invoice-modified" => ListEventTypeName.InvoiceModified,
                "invoice-refunded" => ListEventTypeName.InvoiceRefunded,
                "invoice-reissued" => ListEventTypeName.InvoiceReissued,
                "kms-issuer-created" => ListEventTypeName.KmsIssuerCreated,
                "kms-issuer-deleted" => ListEventTypeName.KmsIssuerDeleted,
                "kms-issuer-key-activated" => ListEventTypeName.KmsIssuerKeyActivated,
                "kms-issuer-key-created" => ListEventTypeName.KmsIssuerKeyCreated,
                "kms-issuer-key-revoked" => ListEventTypeName.KmsIssuerKeyRevoked,
                "kms-issuer-key-rotated" => ListEventTypeName.KmsIssuerKeyRotated,
                "kms-issuer-policy-created" => ListEventTypeName.KmsIssuerPolicyCreated,
                "kms-issuer-policy-deleted" => ListEventTypeName.KmsIssuerPolicyDeleted,
                "kms-issuer-policy-updated" => ListEventTypeName.KmsIssuerPolicyUpdated,
                "kms-issuer-updated" => ListEventTypeName.KmsIssuerUpdated,
                "log-drain-created" => ListEventTypeName.LogDrainCreated,
                "log-drain-deleted" => ListEventTypeName.LogDrainDeleted,
                "log-drain-disabled" => ListEventTypeName.LogDrainDisabled,
                "log-drain-enabled" => ListEventTypeName.LogDrainEnabled,
                "login" => ListEventTypeName.Login,
                "login-connection-linked" => ListEventTypeName.LoginConnectionLinked,
                "login-connection-unlinked" => ListEventTypeName.LoginConnectionUnlinked,
                "managed-project-config-updated" => ListEventTypeName.ManagedProjectConfigUpdated,
                "managed-project-request-token-created" => ListEventTypeName.ManagedProjectRequestTokenCreated,
                "manual-deployment-promotion-created" => ListEventTypeName.ManualDeploymentPromotionCreated,
                "marketplace-auto-card-collection-updated" => ListEventTypeName.MarketplaceAutoCardCollectionUpdated,
                "marketplace-billing-collection-updated" => ListEventTypeName.MarketplaceBillingCollectionUpdated,
                "marketplace-flex-commit-opt-in" => ListEventTypeName.MarketplaceFlexCommitOptIn,
                "marketplace-integration-allowlist-updated" => ListEventTypeName.MarketplaceIntegrationAllowlistUpdated,
                "messageboard-channel-created" => ListEventTypeName.MessageboardChannelCreated,
                "messageboard-channel-updated" => ListEventTypeName.MessageboardChannelUpdated,
                "messageboard-created" => ListEventTypeName.MessageboardCreated,
                "messageboard-deleted" => ListEventTypeName.MessageboardDeleted,
                "messageboard-grant-created" => ListEventTypeName.MessageboardGrantCreated,
                "messageboard-grant-revoked" => ListEventTypeName.MessageboardGrantRevoked,
                "messageboard-grant-updated" => ListEventTypeName.MessageboardGrantUpdated,
                "messageboard-private-channel-created" => ListEventTypeName.MessageboardPrivateChannelCreated,
                "messageboard-private-channel-updated" => ListEventTypeName.MessageboardPrivateChannelUpdated,
                "messageboard-private-created" => ListEventTypeName.MessageboardPrivateCreated,
                "messageboard-private-deleted" => ListEventTypeName.MessageboardPrivateDeleted,
                "messageboard-private-grant-created" => ListEventTypeName.MessageboardPrivateGrantCreated,
                "messageboard-private-grant-revoked" => ListEventTypeName.MessageboardPrivateGrantRevoked,
                "messageboard-private-grant-updated" => ListEventTypeName.MessageboardPrivateGrantUpdated,
                "messageboard-private-project-granted" => ListEventTypeName.MessageboardPrivateProjectGranted,
                "messageboard-private-project-revoked" => ListEventTypeName.MessageboardPrivateProjectRevoked,
                "messageboard-private-restored" => ListEventTypeName.MessageboardPrivateRestored,
                "messageboard-private-sync-created" => ListEventTypeName.MessageboardPrivateSyncCreated,
                "messageboard-private-sync-removed" => ListEventTypeName.MessageboardPrivateSyncRemoved,
                "messageboard-private-updated" => ListEventTypeName.MessageboardPrivateUpdated,
                "messageboard-project-channel-created" => ListEventTypeName.MessageboardProjectChannelCreated,
                "messageboard-project-created" => ListEventTypeName.MessageboardProjectCreated,
                "messageboard-project-granted" => ListEventTypeName.MessageboardProjectGranted,
                "messageboard-project-private-channel-created" => ListEventTypeName.MessageboardProjectPrivateChannelCreated,
                "messageboard-project-revoked" => ListEventTypeName.MessageboardProjectRevoked,
                "messageboard-restored" => ListEventTypeName.MessageboardRestored,
                "messageboard-schema-registered" => ListEventTypeName.MessageboardSchemaRegistered,
                "messageboard-sync-created" => ListEventTypeName.MessageboardSyncCreated,
                "messageboard-sync-removed" => ListEventTypeName.MessageboardSyncRemoved,
                "messageboard-updated" => ListEventTypeName.MessageboardUpdated,
                "messageboard-visibility-updated" => ListEventTypeName.MessageboardVisibilityUpdated,
                "microfrontend-group-added" => ListEventTypeName.MicrofrontendGroupAdded,
                "microfrontend-group-deleted" => ListEventTypeName.MicrofrontendGroupDeleted,
                "microfrontend-group-updated" => ListEventTypeName.MicrofrontendGroupUpdated,
                "microfrontend-project-added-to-group" => ListEventTypeName.MicrofrontendProjectAddedToGroup,
                "microfrontend-project-removed-from-group" => ListEventTypeName.MicrofrontendProjectRemovedFromGroup,
                "microfrontend-project-updated" => ListEventTypeName.MicrofrontendProjectUpdated,
                "monitoring-alert-updated" => ListEventTypeName.MonitoringAlertUpdated,
                "monitoring-disabled" => ListEventTypeName.MonitoringDisabled,
                "monitoring-enabled" => ListEventTypeName.MonitoringEnabled,
                "oauth-app-connection-created" => ListEventTypeName.OauthAppConnectionCreated,
                "oauth-app-connection-removed" => ListEventTypeName.OauthAppConnectionRemoved,
                "oauth-app-connection-updated" => ListEventTypeName.OauthAppConnectionUpdated,
                "oauth-app-created" => ListEventTypeName.OauthAppCreated,
                "oauth-app-deleted" => ListEventTypeName.OauthAppDeleted,
                "oauth-app-secret-deleted" => ListEventTypeName.OauthAppSecretDeleted,
                "oauth-app-secret-generated" => ListEventTypeName.OauthAppSecretGenerated,
                "oauth-app-token-created" => ListEventTypeName.OauthAppTokenCreated,
                "oauth-app-updated" => ListEventTypeName.OauthAppUpdated,
                "observability-disabled" => ListEventTypeName.ObservabilityDisabled,
                "observability-enabled" => ListEventTypeName.ObservabilityEnabled,
                "observability-plus-project-disabled" => ListEventTypeName.ObservabilityPlusProjectDisabled,
                "observability-plus-project-enabled" => ListEventTypeName.ObservabilityPlusProjectEnabled,
                "oidc-policy-created" => ListEventTypeName.OidcPolicyCreated,
                "oidc-policy-deleted" => ListEventTypeName.OidcPolicyDeleted,
                "oidc-policy-updated" => ListEventTypeName.OidcPolicyUpdated,
                "oidc-policy-used-to-obtain-app-token" => ListEventTypeName.OidcPolicyUsedToObtainAppToken,
                "org-firewall-config-modified" => ListEventTypeName.OrgFirewallConfigModified,
                "org-firewall-config-promoted" => ListEventTypeName.OrgFirewallConfigPromoted,
                "organization-admin-grant" => ListEventTypeName.OrganizationAdminGrant,
                "organization-admin-invite-revoked" => ListEventTypeName.OrganizationAdminInviteRevoked,
                "organization-admin-removed" => ListEventTypeName.OrganizationAdminRemoved,
                "organization-avatar-update" => ListEventTypeName.OrganizationAvatarUpdate,
                "organization-create" => ListEventTypeName.OrganizationCreate,
                "organization-delete" => ListEventTypeName.OrganizationDelete,
                "organization-domain-verification-created" => ListEventTypeName.OrganizationDomainVerificationCreated,
                "organization-domain-verification-deleted" => ListEventTypeName.OrganizationDomainVerificationDeleted,
                "organization-domain-verification-verified" => ListEventTypeName.OrganizationDomainVerificationVerified,
                "organization-dsync-activate" => ListEventTypeName.OrganizationDsyncActivate,
                "organization-dsync-delete" => ListEventTypeName.OrganizationDsyncDelete,
                "organization-dsync-group-delete" => ListEventTypeName.OrganizationDsyncGroupDelete,
                "organization-dsync-group-upsert" => ListEventTypeName.OrganizationDsyncGroupUpsert,
                "organization-dsync-sync-start" => ListEventTypeName.OrganizationDsyncSyncStart,
                "organization-emu-domains-merged" => ListEventTypeName.OrganizationEmuDomainsMerged,
                "organization-emu-team-updated" => ListEventTypeName.OrganizationEmuTeamUpdated,
                "organization-emu-updated" => ListEventTypeName.OrganizationEmuUpdated,
                "organization-mfa-updated" => ListEventTypeName.OrganizationMfaUpdated,
                "organization-name-update" => ListEventTypeName.OrganizationNameUpdate,
                "organization-slug-update" => ListEventTypeName.OrganizationSlugUpdate,
                "organization-sso-adopted" => ListEventTypeName.OrganizationSsoAdopted,
                "organization-sso-deleted" => ListEventTypeName.OrganizationSsoDeleted,
                "organization-sso-enforced" => ListEventTypeName.OrganizationSsoEnforced,
                "organization-sso-new-teams-update" => ListEventTypeName.OrganizationSsoNewTeamsUpdate,
                "organization-team-add" => ListEventTypeName.OrganizationTeamAdd,
                "organization-team-create" => ListEventTypeName.OrganizationTeamCreate,
                "organization-team-delete" => ListEventTypeName.OrganizationTeamDelete,
                "organization-team-dsync-update" => ListEventTypeName.OrganizationTeamDsyncUpdate,
                "organization-team-sso-update" => ListEventTypeName.OrganizationTeamSsoUpdate,
                "organization-update-account-flow-dismissed" => ListEventTypeName.OrganizationUpdateAccountFlowDismissed,
                "organization-update-account-flow-triggered" => ListEventTypeName.OrganizationUpdateAccountFlowTriggered,
                "owner-blocked" => ListEventTypeName.OwnerBlocked,
                "owner-soft-blocked" => ListEventTypeName.OwnerSoftBlocked,
                "owner-soft-unblocked" => ListEventTypeName.OwnerSoftUnblocked,
                "owner-unblocked" => ListEventTypeName.OwnerUnblocked,
                "page-integrity-config-updated" => ListEventTypeName.PageIntegrityConfigUpdated,
                "page-integrity-header-approved" => ListEventTypeName.PageIntegrityHeaderApproved,
                "page-integrity-header-rejected" => ListEventTypeName.PageIntegrityHeaderRejected,
                "page-integrity-inventory-cleared" => ListEventTypeName.PageIntegrityInventoryCleared,
                "page-integrity-resource-approved" => ListEventTypeName.PageIntegrityResourceApproved,
                "page-integrity-resource-deleted" => ListEventTypeName.PageIntegrityResourceDeleted,
                "page-integrity-resource-rejected" => ListEventTypeName.PageIntegrityResourceRejected,
                "page-integrity-script-approval-rule-created" => ListEventTypeName.PageIntegrityScriptApprovalRuleCreated,
                "page-integrity-script-approval-rule-deleted" => ListEventTypeName.PageIntegrityScriptApprovalRuleDeleted,
                "passkey-created" => ListEventTypeName.PasskeyCreated,
                "passkey-deleted" => ListEventTypeName.PasskeyDeleted,
                "passkey-updated" => ListEventTypeName.PasskeyUpdated,
                "passport-access-granted" => ListEventTypeName.PassportAccessGranted,
                "password-protection-disabled" => ListEventTypeName.PasswordProtectionDisabled,
                "password-protection-enabled" => ListEventTypeName.PasswordProtectionEnabled,
                "payment-method-added" => ListEventTypeName.PaymentMethodAdded,
                "payment-method-default-updated" => ListEventTypeName.PaymentMethodDefaultUpdated,
                "payment-method-removed" => ListEventTypeName.PaymentMethodRemoved,
                "perimeter-created" => ListEventTypeName.PerimeterCreated,
                "perimeter-deleted" => ListEventTypeName.PerimeterDeleted,
                "perimeter-renamed" => ListEventTypeName.PerimeterRenamed,
                "perimeter-rolled-back" => ListEventTypeName.PerimeterRolledBack,
                "perimeter-updated" => ListEventTypeName.PerimeterUpdated,
                "plan" => ListEventTypeName.Plan,
                "plan-cancelation-scheduled" => ListEventTypeName.PlanCancelationScheduled,
                "plan-cancelation-unscheduled" => ListEventTypeName.PlanCancelationUnscheduled,
                "preview-deployment-suffix-disabled" => ListEventTypeName.PreviewDeploymentSuffixDisabled,
                "preview-deployment-suffix-enabled" => ListEventTypeName.PreviewDeploymentSuffixEnabled,
                "preview-deployment-suffix-update" => ListEventTypeName.PreviewDeploymentSuffixUpdate,
                "privatelink-endpoint-created" => ListEventTypeName.PrivatelinkEndpointCreated,
                "privatelink-endpoint-deleted" => ListEventTypeName.PrivatelinkEndpointDeleted,
                "privatelink-endpoint-reconciled" => ListEventTypeName.PrivatelinkEndpointReconciled,
                "privatelink-endpoint-updated" => ListEventTypeName.PrivatelinkEndpointUpdated,
                "product-paused" => ListEventTypeName.ProductPaused,
                "product-resumed" => ListEventTypeName.ProductResumed,
                "production-branch-updated" => ListEventTypeName.ProductionBranchUpdated,
                "project-add-alias" => ListEventTypeName.ProjectAddAlias,
                "project-add-redirect" => ListEventTypeName.ProjectAddRedirect,
                "project-affected-projects-deployments-updated" => ListEventTypeName.ProjectAffectedProjectsDeploymentsUpdated,
                "project-alias-configured-change" => ListEventTypeName.ProjectAliasConfiguredChange,
                "project-analytics-disabled" => ListEventTypeName.ProjectAnalyticsDisabled,
                "project-analytics-enabled" => ListEventTypeName.ProjectAnalyticsEnabled,
                "project-auto-assign-custom-production-domains-updated" => ListEventTypeName.ProjectAutoAssignCustomProductionDomainsUpdated,
                "project-automation-bypass" => ListEventTypeName.ProjectAutomationBypass,
                "project-avatar-dark-mode-update" => ListEventTypeName.ProjectAvatarDarkModeUpdate,
                "project-avatar-update" => ListEventTypeName.ProjectAvatarUpdate,
                "project-build-command-updated" => ListEventTypeName.ProjectBuildCommandUpdated,
                "project-build-logs-and-source-protection-updated" => ListEventTypeName.ProjectBuildLogsAndSourceProtectionUpdated,
                "project-build-machine-architecture-updated" => ListEventTypeName.ProjectBuildMachineArchitectureUpdated,
                "project-build-machine-updated" => ListEventTypeName.ProjectBuildMachineUpdated,
                "project-card-widget-preference-updated" => ListEventTypeName.ProjectCardWidgetPreferenceUpdated,
                "project-client-cert-delete" => ListEventTypeName.ProjectClientCertDelete,
                "project-client-cert-upload" => ListEventTypeName.ProjectClientCertUpload,
                "project-connect-configurations" => ListEventTypeName.ProjectConnectConfigurations,
                "project-consolidated-git-commit-status-updated" => ListEventTypeName.ProjectConsolidatedGitCommitStatusUpdated,
                "project-created" => ListEventTypeName.ProjectCreated,
                "project-cron-jobs-toggled" => ListEventTypeName.ProjectCronJobsToggled,
                "project-custom-environment-created" => ListEventTypeName.ProjectCustomEnvironmentCreated,
                "project-custom-environment-deleted" => ListEventTypeName.ProjectCustomEnvironmentDeleted,
                "project-custom-environment-schedules-default-updated" => ListEventTypeName.ProjectCustomEnvironmentSchedulesDefaultUpdated,
                "project-custom-environment-updated" => ListEventTypeName.ProjectCustomEnvironmentUpdated,
                "project-customer-success-code-visibility-updated" => ListEventTypeName.ProjectCustomerSuccessCodeVisibilityUpdated,
                "project-delete" => ListEventTypeName.ProjectDelete,
                "project-deployment-policy-updated" => ListEventTypeName.ProjectDeploymentPolicyUpdated,
                "project-deployment-retention-updated" => ListEventTypeName.ProjectDeploymentRetentionUpdated,
                "project-directory-listing" => ListEventTypeName.ProjectDirectoryListing,
                "project-domain-deleted" => ListEventTypeName.ProjectDomainDeleted,
                "project-domain-moved" => ListEventTypeName.ProjectDomainMoved,
                "project-domain-unverified" => ListEventTypeName.ProjectDomainUnverified,
                "project-domain-updated" => ListEventTypeName.ProjectDomainUpdated,
                "project-domain-verified" => ListEventTypeName.ProjectDomainVerified,
                "project-elastic-concurrency-updated" => ListEventTypeName.ProjectElasticConcurrencyUpdated,
                "project-expiration-locked" => ListEventTypeName.ProjectExpirationLocked,
                "project-expiration-reached" => ListEventTypeName.ProjectExpirationReached,
                "project-expiration-removed" => ListEventTypeName.ProjectExpirationRemoved,
                "project-expiration-scheduled" => ListEventTypeName.ProjectExpirationScheduled,
                "project-expiration-unlocked" => ListEventTypeName.ProjectExpirationUnlocked,
                "project-external-rewrite-caching-updated" => ListEventTypeName.ProjectExternalRewriteCachingUpdated,
                "project-framework-updated" => ListEventTypeName.ProjectFrameworkUpdated,
                "project-function-cpu-memory" => ListEventTypeName.ProjectFunctionCpuMemory,
                "project-function-failover" => ListEventTypeName.ProjectFunctionFailover,
                "project-function-max-duration" => ListEventTypeName.ProjectFunctionMaxDuration,
                "project-function-regions" => ListEventTypeName.ProjectFunctionRegions,
                "project-functions-beta-updated" => ListEventTypeName.ProjectFunctionsBetaUpdated,
                "project-functions-fluid-disabled" => ListEventTypeName.ProjectFunctionsFluidDisabled,
                "project-functions-fluid-enabled" => ListEventTypeName.ProjectFunctionsFluidEnabled,
                "project-git-commit-comments-toggled" => ListEventTypeName.ProjectGitCommitCommentsToggled,
                "project-git-commit-status-toggled" => ListEventTypeName.ProjectGitCommitStatusToggled,
                "project-git-create-deployments-toggled" => ListEventTypeName.ProjectGitCreateDeploymentsToggled,
                "project-git-credential-attestation-created" => ListEventTypeName.ProjectGitCredentialAttestationCreated,
                "project-git-credential-attestation-deleted" => ListEventTypeName.ProjectGitCredentialAttestationDeleted,
                "project-git-credential-bound-created" => ListEventTypeName.ProjectGitCredentialBoundCreated,
                "project-git-credential-bound-deleted" => ListEventTypeName.ProjectGitCredentialBoundDeleted,
                "project-git-credential-bound-updated" => ListEventTypeName.ProjectGitCredentialBoundUpdated,
                "project-git-credential-grant-attestation-revoked" => ListEventTypeName.ProjectGitCredentialGrantAttestationRevoked,
                "project-git-credential-grant-attested" => ListEventTypeName.ProjectGitCredentialGrantAttested,
                "project-git-credential-grant-created" => ListEventTypeName.ProjectGitCredentialGrantCreated,
                "project-git-credential-grant-deleted" => ListEventTypeName.ProjectGitCredentialGrantDeleted,
                "project-git-credential-grant-updated" => ListEventTypeName.ProjectGitCredentialGrantUpdated,
                "project-git-credential-token-minted" => ListEventTypeName.ProjectGitCredentialTokenMinted,
                "project-git-fork-protection-updated" => ListEventTypeName.ProjectGitForkProtectionUpdated,
                "project-git-lfs-toggled" => ListEventTypeName.ProjectGitLfsToggled,
                "project-git-pr-comments-toggled" => ListEventTypeName.ProjectGitPrCommentsToggled,
                "project-git-repository-connected" => ListEventTypeName.ProjectGitRepositoryConnected,
                "project-git-repository-disconnected" => ListEventTypeName.ProjectGitRepositoryDisconnected,
                "project-git-repository-dispatch-events-toggled" => ListEventTypeName.ProjectGitRepositoryDispatchEventsToggled,
                "project-git-require-verified-commits-toggled" => ListEventTypeName.ProjectGitRequireVerifiedCommitsToggled,
                "project-ignored-build-step-updated" => ListEventTypeName.ProjectIgnoredBuildStepUpdated,
                "project-install-command-updated" => ListEventTypeName.ProjectInstallCommandUpdated,
                "project-member-added" => ListEventTypeName.ProjectMemberAdded,
                "project-member-invited" => ListEventTypeName.ProjectMemberInvited,
                "project-member-removed" => ListEventTypeName.ProjectMemberRemoved,
                "project-member-removed-batch" => ListEventTypeName.ProjectMemberRemovedBatch,
                "project-member-updated" => ListEventTypeName.ProjectMemberUpdated,
                "project-move-in-success" => ListEventTypeName.ProjectMoveInSuccess,
                "project-move-out-failed" => ListEventTypeName.ProjectMoveOutFailed,
                "project-move-out-started" => ListEventTypeName.ProjectMoveOutStarted,
                "project-move-out-success" => ListEventTypeName.ProjectMoveOutSuccess,
                "project-name" => ListEventTypeName.ProjectName,
                "project-node-version-updated" => ListEventTypeName.ProjectNodeVersionUpdated,
                "project-oidc-issuer-mode-updated" => ListEventTypeName.ProjectOidcIssuerModeUpdated,
                "project-oidc-token-created" => ListEventTypeName.ProjectOidcTokenCreated,
                "project-options-allowlist" => ListEventTypeName.ProjectOptionsAllowlist,
                "project-output-directory-updated" => ListEventTypeName.ProjectOutputDirectoryUpdated,
                "project-passport-updated" => ListEventTypeName.ProjectPassportUpdated,
                "project-password-protection" => ListEventTypeName.ProjectPasswordProtection,
                "project-paused" => ListEventTypeName.ProjectPaused,
                "project-perimeters-updated" => ListEventTypeName.ProjectPerimetersUpdated,
                "project-preview-deployment-suffix" => ListEventTypeName.ProjectPreviewDeploymentSuffix,
                "project-preview-environment-branch-tracking-updated" => ListEventTypeName.ProjectPreviewEnvironmentBranchTrackingUpdated,
                "project-prioritize-production-builds-updated" => ListEventTypeName.ProjectPrioritizeProductionBuildsUpdated,
                "project-program-enrollment-changed" => ListEventTypeName.ProjectProgramEnrollmentChanged,
                "project-protected-sourcemaps-updated" => ListEventTypeName.ProjectProtectedSourcemapsUpdated,
                "project-remove-vercel-request-headers-updated" => ListEventTypeName.ProjectRemoveVercelRequestHeadersUpdated,
                "project-rollback-description-updated" => ListEventTypeName.ProjectRollbackDescriptionUpdated,
                "project-rolling-release-aborted" => ListEventTypeName.ProjectRollingReleaseAborted,
                "project-rolling-release-approved" => ListEventTypeName.ProjectRollingReleaseApproved,
                "project-rolling-release-completed" => ListEventTypeName.ProjectRollingReleaseCompleted,
                "project-rolling-release-configured" => ListEventTypeName.ProjectRollingReleaseConfigured,
                "project-rolling-release-continued" => ListEventTypeName.ProjectRollingReleaseContinued,
                "project-rolling-release-disabled" => ListEventTypeName.ProjectRollingReleaseDisabled,
                "project-rolling-release-enabled" => ListEventTypeName.ProjectRollingReleaseEnabled,
                "project-rolling-release-paused" => ListEventTypeName.ProjectRollingReleasePaused,
                "project-rolling-release-started" => ListEventTypeName.ProjectRollingReleaseStarted,
                "project-rolling-release-timer" => ListEventTypeName.ProjectRollingReleaseTimer,
                "project-root-directory-updated" => ListEventTypeName.ProjectRootDirectoryUpdated,
                "project-routes-version-promoted" => ListEventTypeName.ProjectRoutesVersionPromoted,
                "project-routes-version-restored" => ListEventTypeName.ProjectRoutesVersionRestored,
                "project-sandbox-config-updated" => ListEventTypeName.ProjectSandboxConfigUpdated,
                "project-sandbox-url-protection-updated" => ListEventTypeName.ProjectSandboxUrlProtectionUpdated,
                "project-skew-protection-allowed-domains-updated" => ListEventTypeName.ProjectSkewProtectionAllowedDomainsUpdated,
                "project-skew-protection-max-age-updated" => ListEventTypeName.ProjectSkewProtectionMaxAgeUpdated,
                "project-skew-protection-threshold-updated" => ListEventTypeName.ProjectSkewProtectionThresholdUpdated,
                "project-source-files-outside-root-directory-updated" => ListEventTypeName.ProjectSourceFilesOutsideRootDirectoryUpdated,
                "project-speed-insights-disabled" => ListEventTypeName.ProjectSpeedInsightsDisabled,
                "project-speed-insights-enabled" => ListEventTypeName.ProjectSpeedInsightsEnabled,
                "project-speed-insights-free-data-started" => ListEventTypeName.ProjectSpeedInsightsFreeDataStarted,
                "project-sso-protection" => ListEventTypeName.ProjectSsoProtection,
                "project-static-ips-updated" => ListEventTypeName.ProjectStaticIpsUpdated,
                "project-transfer-request-accepted" => ListEventTypeName.ProjectTransferRequestAccepted,
                "project-transfer-request-canceled" => ListEventTypeName.ProjectTransferRequestCanceled,
                "project-transfer-request-created" => ListEventTypeName.ProjectTransferRequestCreated,
                "project-transfer-request-rejected" => ListEventTypeName.ProjectTransferRequestRejected,
                "project-transfer-request-rejected-by-destination" => ListEventTypeName.ProjectTransferRequestRejectedByDestination,
                "project-trusted-ips" => ListEventTypeName.ProjectTrustedIps,
                "project-trusted-sources" => ListEventTypeName.ProjectTrustedSources,
                "project-unpaused" => ListEventTypeName.ProjectUnpaused,
                "project-web-analytics-disabled" => ListEventTypeName.ProjectWebAnalyticsDisabled,
                "project-web-analytics-enabled" => ListEventTypeName.ProjectWebAnalyticsEnabled,
                "protected-git-scope-added" => ListEventTypeName.ProtectedGitScopeAdded,
                "protected-git-scope-removed" => ListEventTypeName.ProtectedGitScopeRemoved,
                "repository-ci-env-variable-create" => ListEventTypeName.RepositoryCiEnvVariableCreate,
                "repository-ci-env-variable-delete" => ListEventTypeName.RepositoryCiEnvVariableDelete,
                "repository-ci-env-variable-update" => ListEventTypeName.RepositoryCiEnvVariableUpdate,
                "runtime-cache-purge-all" => ListEventTypeName.RuntimeCachePurgeAll,
                "saml-connection-created" => ListEventTypeName.SamlConnectionCreated,
                "saml-connection-deleted" => ListEventTypeName.SamlConnectionDeleted,
                "saml-idp-material-deleted" => ListEventTypeName.SamlIdpMaterialDeleted,
                "saml-idp-material-pending-set" => ListEventTypeName.SamlIdpMaterialPendingSet,
                "saml-idp-material-set" => ListEventTypeName.SamlIdpMaterialSet,
                "saml-idp-material-system-deleted" => ListEventTypeName.SamlIdpMaterialSystemDeleted,
                "saml-idp-material-system-set" => ListEventTypeName.SamlIdpMaterialSystemSet,
                "saml-login-provider-changed" => ListEventTypeName.SamlLoginProviderChanged,
                "sandbox-ai-gateway-credentials-configured" => ListEventTypeName.SandboxAiGatewayCredentialsConfigured,
                "sandbox-alias-assigned" => ListEventTypeName.SandboxAliasAssigned,
                "sandbox-alias-delete" => ListEventTypeName.SandboxAliasDelete,
                "sandbox-drive-created" => ListEventTypeName.SandboxDriveCreated,
                "sandbox-drive-deleted" => ListEventTypeName.SandboxDriveDeleted,
                "sandbox-drive-snapshot-created" => ListEventTypeName.SandboxDriveSnapshotCreated,
                "sandbox-drive-snapshot-deleted" => ListEventTypeName.SandboxDriveSnapshotDeleted,
                "sandbox-expiry-notification-lead-time-updated" => ListEventTypeName.SandboxExpiryNotificationLeadTimeUpdated,
                "sandbox-npm-credentials-configured" => ListEventTypeName.SandboxNpmCredentialsConfigured,
                "sandbox-processes-updated" => ListEventTypeName.SandboxProcessesUpdated,
                "sandbox-signed-commit-identity-configured" => ListEventTypeName.SandboxSignedCommitIdentityConfigured,
                "sandbox-snapshot-regions-updated" => ListEventTypeName.SandboxSnapshotRegionsUpdated,
                "scale" => ListEventTypeName.Scale,
                "scale-auto" => ListEventTypeName.ScaleAuto,
                "schedule-created" => ListEventTypeName.ScheduleCreated,
                "schedule-deleted" => ListEventTypeName.ScheduleDeleted,
                "schedule-disabled" => ListEventTypeName.ScheduleDisabled,
                "schedule-enabled" => ListEventTypeName.ScheduleEnabled,
                "schedule-invoked" => ListEventTypeName.ScheduleInvoked,
                "schedule-payload-read" => ListEventTypeName.SchedulePayloadRead,
                "schedule-updated" => ListEventTypeName.ScheduleUpdated,
                "secondary-email-added" => ListEventTypeName.SecondaryEmailAdded,
                "secondary-email-removed" => ListEventTypeName.SecondaryEmailRemoved,
                "secondary-email-verified" => ListEventTypeName.SecondaryEmailVerified,
                "secret-add" => ListEventTypeName.SecretAdd,
                "secret-delete" => ListEventTypeName.SecretDelete,
                "secret-rename" => ListEventTypeName.SecretRename,
                "security-list-created" => ListEventTypeName.SecurityListCreated,
                "security-list-deleted" => ListEventTypeName.SecurityListDeleted,
                "security-list-updated" => ListEventTypeName.SecurityListUpdated,
                "security-plus-updated" => ListEventTypeName.SecurityPlusUpdated,
                "set-bio" => ListEventTypeName.SetBio,
                "set-name" => ListEventTypeName.SetName,
                "set-profiles" => ListEventTypeName.SetProfiles,
                "set-scale" => ListEventTypeName.SetScale,
                "shared-env-variable-create" => ListEventTypeName.SharedEnvVariableCreate,
                "shared-env-variable-delete" => ListEventTypeName.SharedEnvVariableDelete,
                "shared-env-variable-read" => ListEventTypeName.SharedEnvVariableRead,
                "shared-env-variable-repo-link" => ListEventTypeName.SharedEnvVariableRepoLink,
                "shared-env-variable-repo-unlink" => ListEventTypeName.SharedEnvVariableRepoUnlink,
                "shared-env-variable-update" => ListEventTypeName.SharedEnvVariableUpdate,
                "show-ip-addresses" => ListEventTypeName.ShowIpAddresses,
                "signup" => ListEventTypeName.Signup,
                "signup-via-bitbucket" => ListEventTypeName.SignupViaBitbucket,
                "signup-via-github" => ListEventTypeName.SignupViaGithub,
                "signup-via-gitlab" => ListEventTypeName.SignupViaGitlab,
                "speed-insights-settings-updated" => ListEventTypeName.SpeedInsightsSettingsUpdated,
                "spend-created" => ListEventTypeName.SpendCreated,
                "spend-deleted" => ListEventTypeName.SpendDeleted,
                "spend-updated" => ListEventTypeName.SpendUpdated,
                "sso-login" => ListEventTypeName.SsoLogin,
                "startup-terms-accepted" => ListEventTypeName.StartupTermsAccepted,
                "storage-accept-tos" => ListEventTypeName.StorageAcceptTos,
                "storage-access-token-set" => ListEventTypeName.StorageAccessTokenSet,
                "storage-accessed-data-browser" => ListEventTypeName.StorageAccessedDataBrowser,
                "storage-connect-project" => ListEventTypeName.StorageConnectProject,
                "storage-create" => ListEventTypeName.StorageCreate,
                "storage-delete" => ListEventTypeName.StorageDelete,
                "storage-disconnect-project" => ListEventTypeName.StorageDisconnectProject,
                "storage-disconnect-projects" => ListEventTypeName.StorageDisconnectProjects,
                "storage-inactive-store-deleted" => ListEventTypeName.StorageInactiveStoreDeleted,
                "storage-reset-credentials" => ListEventTypeName.StorageResetCredentials,
                "storage-resource-repl-command" => ListEventTypeName.StorageResourceReplCommand,
                "storage-set-locked" => ListEventTypeName.StorageSetLocked,
                "storage-transfer-in-success" => ListEventTypeName.StorageTransferInSuccess,
                "storage-transfer-out-success" => ListEventTypeName.StorageTransferOutSuccess,
                "storage-transfer-request-created" => ListEventTypeName.StorageTransferRequestCreated,
                "storage-update" => ListEventTypeName.StorageUpdate,
                "storage-update-project-connection" => ListEventTypeName.StorageUpdateProjectConnection,
                "storage-upgrade-project-connection-to-oidc" => ListEventTypeName.StorageUpgradeProjectConnectionToOidc,
                "storage-view-secret" => ListEventTypeName.StorageViewSecret,
                "strict-connectors" => ListEventTypeName.StrictConnectors,
                "strict-deployment-protection-settings" => ListEventTypeName.StrictDeploymentProtectionSettings,
                "strict-password-protection-settings" => ListEventTypeName.StrictPasswordProtectionSettings,
                "strict-shareable-links" => ListEventTypeName.StrictShareableLinks,
                "subscription-created" => ListEventTypeName.SubscriptionCreated,
                "subscription-product-added" => ListEventTypeName.SubscriptionProductAdded,
                "subscription-product-removed" => ListEventTypeName.SubscriptionProductRemoved,
                "subscription-updated" => ListEventTypeName.SubscriptionUpdated,
                "support-session-created" => ListEventTypeName.SupportSessionCreated,
                "team" => ListEventTypeName.Team,
                "team-agent-billing-migration-decision-changed" => ListEventTypeName.TeamAgentBillingMigrationDecisionChanged,
                "team-avatar-update" => ListEventTypeName.TeamAvatarUpdate,
                "team-collaboration-settings-updated" => ListEventTypeName.TeamCollaborationSettingsUpdated,
                "team-data-cache-user-disabled-updated" => ListEventTypeName.TeamDataCacheUserDisabledUpdated,
                "team-default-build-machine-updated" => ListEventTypeName.TeamDefaultBuildMachineUpdated,
                "team-default-passport-updated" => ListEventTypeName.TeamDefaultPassportUpdated,
                "team-delete" => ListEventTypeName.TeamDelete,
                "team-deployment-policy-updated" => ListEventTypeName.TeamDeploymentPolicyUpdated,
                "team-deployment-storage-high-retention-opt-in" => ListEventTypeName.TeamDeploymentStorageHighRetentionOptIn,
                "team-deployment-storage-retention-opt-out" => ListEventTypeName.TeamDeploymentStorageRetentionOptOut,
                "team-domain-verification-created" => ListEventTypeName.TeamDomainVerificationCreated,
                "team-domain-verification-deleted" => ListEventTypeName.TeamDomainVerificationDeleted,
                "team-domain-verification-verified" => ListEventTypeName.TeamDomainVerificationVerified,
                "team-email-domain-update" => ListEventTypeName.TeamEmailDomainUpdate,
                "team-emu-updated" => ListEventTypeName.TeamEmuUpdated,
                "team-ended-trial" => ListEventTypeName.TeamEndedTrial,
                "team-firewall-config-modified" => ListEventTypeName.TeamFirewallConfigModified,
                "team-firewall-config-promoted" => ListEventTypeName.TeamFirewallConfigPromoted,
                "team-git-repository-dispatch-events-toggled" => ListEventTypeName.TeamGitRepositoryDispatchEventsToggled,
                "team-git-require-verified-commits-toggled" => ListEventTypeName.TeamGitRequireVerifiedCommitsToggled,
                "team-invite-bulk-delete" => ListEventTypeName.TeamInviteBulkDelete,
                "team-invite-code-reset" => ListEventTypeName.TeamInviteCodeReset,
                "team-invite-link-created" => ListEventTypeName.TeamInviteLinkCreated,
                "team-invite-link-deleted" => ListEventTypeName.TeamInviteLinkDeleted,
                "team-ip-blocking-rules-created" => ListEventTypeName.TeamIpBlockingRulesCreated,
                "team-ip-blocking-rules-removed" => ListEventTypeName.TeamIpBlockingRulesRemoved,
                "team-member-add" => ListEventTypeName.TeamMemberAdd,
                "team-member-confirm-request" => ListEventTypeName.TeamMemberConfirmRequest,
                "team-member-decline-request" => ListEventTypeName.TeamMemberDeclineRequest,
                "team-member-delete" => ListEventTypeName.TeamMemberDelete,
                "team-member-entitlement-added" => ListEventTypeName.TeamMemberEntitlementAdded,
                "team-member-entitlement-canceled" => ListEventTypeName.TeamMemberEntitlementCanceled,
                "team-member-entitlement-reactivated" => ListEventTypeName.TeamMemberEntitlementReactivated,
                "team-member-entitlement-removed" => ListEventTypeName.TeamMemberEntitlementRemoved,
                "team-member-join" => ListEventTypeName.TeamMemberJoin,
                "team-member-leave" => ListEventTypeName.TeamMemberLeave,
                "team-member-request-access" => ListEventTypeName.TeamMemberRequestAccess,
                "team-member-role-update" => ListEventTypeName.TeamMemberRoleUpdate,
                "team-member-sso-authorization-attempt" => ListEventTypeName.TeamMemberSsoAuthorizationAttempt,
                "team-mfa-enforcement-updated" => ListEventTypeName.TeamMfaEnforcementUpdated,
                "team-name-update" => ListEventTypeName.TeamNameUpdate,
                "team-paid-invoice" => ListEventTypeName.TeamPaidInvoice,
                "team-program-enrollment-changed" => ListEventTypeName.TeamProgramEnrollmentChanged,
                "team-remote-caching-purge" => ListEventTypeName.TeamRemoteCachingPurge,
                "team-remote-caching-update" => ListEventTypeName.TeamRemoteCachingUpdate,
                "team-runtime-cache-updated" => ListEventTypeName.TeamRuntimeCacheUpdated,
                "team-saml-enforced" => ListEventTypeName.TeamSamlEnforced,
                "team-saml-roles" => ListEventTypeName.TeamSamlRoles,
                "team-slug-update" => ListEventTypeName.TeamSlugUpdate,
                "team-tokens-invalidated" => ListEventTypeName.TeamTokensInvalidated,
                "tracing-configured" => ListEventTypeName.TracingConfigured,
                "tracing-disabled" => ListEventTypeName.TracingDisabled,
                "tracing-paused" => ListEventTypeName.TracingPaused,
                "tracing-resumed" => ListEventTypeName.TracingResumed,
                "unlink-login-connection" => ListEventTypeName.UnlinkLoginConnection,
                "update-account-flow-dismissed" => ListEventTypeName.UpdateAccountFlowDismissed,
                "update-account-flow-triggered" => ListEventTypeName.UpdateAccountFlowTriggered,
                "user-auto-block-configured" => ListEventTypeName.UserAutoBlockConfigured,
                "user-blocked" => ListEventTypeName.UserBlocked,
                "user-delete" => ListEventTypeName.UserDelete,
                "user-delete-requested" => ListEventTypeName.UserDeleteRequested,
                "user-emu-account-archived" => ListEventTypeName.UserEmuAccountArchived,
                "user-emu-account-deleted" => ListEventTypeName.UserEmuAccountDeleted,
                "user-emu-account-recovered" => ListEventTypeName.UserEmuAccountRecovered,
                "user-emu-account-update-opted-in" => ListEventTypeName.UserEmuAccountUpdateOptedIn,
                "user-emu-account-update-opted-out" => ListEventTypeName.UserEmuAccountUpdateOptedOut,
                "user-emu-recovery-email-sent" => ListEventTypeName.UserEmuRecoveryEmailSent,
                "user-emu-recovery-initiated" => ListEventTypeName.UserEmuRecoveryInitiated,
                "user-emu-toggled" => ListEventTypeName.UserEmuToggled,
                "user-landing-page-updated" => ListEventTypeName.UserLandingPageUpdated,
                "user-mfa-challenge-failed" => ListEventTypeName.UserMfaChallengeFailed,
                "user-mfa-challenge-initiated" => ListEventTypeName.UserMfaChallengeInitiated,
                "user-mfa-challenge-verified" => ListEventTypeName.UserMfaChallengeVerified,
                "user-mfa-change-failed" => ListEventTypeName.UserMfaChangeFailed,
                "user-mfa-configuration-updated" => ListEventTypeName.UserMfaConfigurationUpdated,
                "user-mfa-recovery-code-used" => ListEventTypeName.UserMfaRecoveryCodeUsed,
                "user-mfa-recovery-codes-regenerated" => ListEventTypeName.UserMfaRecoveryCodesRegenerated,
                "user-mfa-removed" => ListEventTypeName.UserMfaRemoved,
                "user-mfa-setup-skipped" => ListEventTypeName.UserMfaSetupSkipped,
                "user-mfa-totp-verification-started" => ListEventTypeName.UserMfaTotpVerificationStarted,
                "user-mfa-totp-verified" => ListEventTypeName.UserMfaTotpVerified,
                "user-phone-removed" => ListEventTypeName.UserPhoneRemoved,
                "user-phone-updated" => ListEventTypeName.UserPhoneUpdated,
                "user-primary-email-updated" => ListEventTypeName.UserPrimaryEmailUpdated,
                "user-provider-email-claim-evaluated" => ListEventTypeName.UserProviderEmailClaimEvaluated,
                "user-sudo-mode-removed" => ListEventTypeName.UserSudoModeRemoved,
                "user-token-created" => ListEventTypeName.UserTokenCreated,
                "user-token-deleted" => ListEventTypeName.UserTokenDeleted,
                "user-tokens-deleted" => ListEventTypeName.UserTokensDeleted,
                "user-unblocked" => ListEventTypeName.UserUnblocked,
                "username" => ListEventTypeName.Username,
                "v0-chat-ai-usage" => ListEventTypeName.V0ChatAiUsage,
                "v0-chat-created" => ListEventTypeName.V0ChatCreated,
                "v0-chat-message-sent" => ListEventTypeName.V0ChatMessageSent,
                "v0-migration-payment-confirmed" => ListEventTypeName.V0MigrationPaymentConfirmed,
                "v0-migration-subscription-completed" => ListEventTypeName.V0MigrationSubscriptionCompleted,
                "v0-shared-pool-credit-limit-default-updated" => ListEventTypeName.V0SharedPoolCreditLimitDefaultUpdated,
                "v0-shared-pool-credit-limit-updated" => ListEventTypeName.V0SharedPoolCreditLimitUpdated,
                "vcr-image-deleted" => ListEventTypeName.VcrImageDeleted,
                "vcr-image-pulled" => ListEventTypeName.VcrImagePulled,
                "vcr-image-pushed" => ListEventTypeName.VcrImagePushed,
                "vcr-repository-created" => ListEventTypeName.VcrRepositoryCreated,
                "vcr-repository-deleted" => ListEventTypeName.VcrRepositoryDeleted,
                "vcr-repository-permission-added" => ListEventTypeName.VcrRepositoryPermissionAdded,
                "vcr-repository-permission-removed" => ListEventTypeName.VcrRepositoryPermissionRemoved,
                "vcr-repository-permissions-cleared" => ListEventTypeName.VcrRepositoryPermissionsCleared,
                "vcr-repository-visibility-changed" => ListEventTypeName.VcrRepositoryVisibilityChanged,
                "vercel-agent-elevated-permissions-approved" => ListEventTypeName.VercelAgentElevatedPermissionsApproved,
                "vercel-agent-elevated-permissions-closed" => ListEventTypeName.VercelAgentElevatedPermissionsClosed,
                "vercel-agent-elevated-permissions-denied" => ListEventTypeName.VercelAgentElevatedPermissionsDenied,
                "vercel-agent-elevated-permissions-requested" => ListEventTypeName.VercelAgentElevatedPermissionsRequested,
                "vercel-agent-security-finding-closed" => ListEventTypeName.VercelAgentSecurityFindingClosed,
                "vercel-agent-security-finding-created" => ListEventTypeName.VercelAgentSecurityFindingCreated,
                "vercel-agent-security-finding-dismissed" => ListEventTypeName.VercelAgentSecurityFindingDismissed,
                "vercel-agent-security-finding-fix-applied" => ListEventTypeName.VercelAgentSecurityFindingFixApplied,
                "vercel-agent-security-finding-reopened" => ListEventTypeName.VercelAgentSecurityFindingReopened,
                "vercel-agent-security-finding-resolved" => ListEventTypeName.VercelAgentSecurityFindingResolved,
                "vercel-agent-security-review-policy-deleted" => ListEventTypeName.VercelAgentSecurityReviewPolicyDeleted,
                "vercel-agent-security-review-policy-updated" => ListEventTypeName.VercelAgentSecurityReviewPolicyUpdated,
                "vercel-agent-session-created" => ListEventTypeName.VercelAgentSessionCreated,
                "vercel-agent-team-trial-credits-applied" => ListEventTypeName.VercelAgentTeamTrialCreditsApplied,
                "vercel-app-installation-request-dismissed" => ListEventTypeName.VercelAppInstallationRequestDismissed,
                "vercel-app-installation-requested" => ListEventTypeName.VercelAppInstallationRequested,
                "vercel-app-installation-updated" => ListEventTypeName.VercelAppInstallationUpdated,
                "vercel-app-installed" => ListEventTypeName.VercelAppInstalled,
                "vercel-app-tokens-revoked" => ListEventTypeName.VercelAppTokensRevoked,
                "vercel-app-uninstalled" => ListEventTypeName.VercelAppUninstalled,
                "vercel-ci-repository-github-runners-updated" => ListEventTypeName.VercelCiRepositoryGithubRunnersUpdated,
                "vercel-ci-repository-settings-updated" => ListEventTypeName.VercelCiRepositorySettingsUpdated,
                "vercel-ci-run-approved" => ListEventTypeName.VercelCiRunApproved,
                "vercel-ci-run-canceled" => ListEventTypeName.VercelCiRunCanceled,
                "vercel-ci-task-analysis-created" => ListEventTypeName.VercelCiTaskAnalysisCreated,
                "vercel-postgres-connection-limit-changed" => ListEventTypeName.VercelPostgresConnectionLimitChanged,
                "vercel-postgres-database-created" => ListEventTypeName.VercelPostgresDatabaseCreated,
                "vercel-postgres-database-deleted" => ListEventTypeName.VercelPostgresDatabaseDeleted,
                "vercel-postgres-database-token-created" => ListEventTypeName.VercelPostgresDatabaseTokenCreated,
                "vercel-postgres-pool-tier-changed" => ListEventTypeName.VercelPostgresPoolTierChanged,
                "vercel-postgres-sql-query-executed" => ListEventTypeName.VercelPostgresSqlQueryExecuted,
                "vercel-toolbar" => ListEventTypeName.VercelToolbar,
                "vpc-peering-connection-accepted" => ListEventTypeName.VpcPeeringConnectionAccepted,
                "vpc-peering-connection-deleted" => ListEventTypeName.VpcPeeringConnectionDeleted,
                "vpc-peering-connection-rejected" => ListEventTypeName.VpcPeeringConnectionRejected,
                "vpc-peering-connection-updated" => ListEventTypeName.VpcPeeringConnectionUpdated,
                "vulnerability-banner-dismissed" => ListEventTypeName.VulnerabilityBannerDismissed,
                "web-analytics-summary-subscription-updated" => ListEventTypeName.WebAnalyticsSummarySubscriptionUpdated,
                "web-analytics-tier-updated" => ListEventTypeName.WebAnalyticsTierUpdated,
                "webhook-created" => ListEventTypeName.WebhookCreated,
                "webhook-deleted" => ListEventTypeName.WebhookDeleted,
                "webhook-updated" => ListEventTypeName.WebhookUpdated,
                "workflow-deployment-key-accessed" => ListEventTypeName.WorkflowDeploymentKeyAccessed,
                "workflow-run-reenqueued" => ListEventTypeName.WorkflowRunReenqueued,
                "xaa-updated" => ListEventTypeName.XaaUpdated,
                _ => null,
            };
        }
    }
}