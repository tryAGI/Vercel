
#nullable enable

namespace Vercel
{
    /// <summary>
    /// The type of the event.<br/>
    /// Example: login
    /// </summary>
    public enum UserEventType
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
    public static class UserEventTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this UserEventType value)
        {
            return value switch
            {
                UserEventType.AccessGroupCreated => "access-group-created",
                UserEventType.AccessGroupDeleted => "access-group-deleted",
                UserEventType.AccessGroupProjectUpdated => "access-group-project-updated",
                UserEventType.AccessGroupUpdated => "access-group-updated",
                UserEventType.AccessGroupUserAdded => "access-group-user-added",
                UserEventType.AccessGroupUserRemoved => "access-group-user-removed",
                UserEventType.AdminAgenticProvisioningAccountUnlinked => "admin-agentic-provisioning-account-unlinked",
                UserEventType.AdminObservabilityDisabled => "admin-observability-disabled",
                UserEventType.AdminPlanUpdated => "admin-plan-updated",
                UserEventType.AdminPreviewDeploymentSuffixClear => "admin-preview-deployment-suffix-clear",
                UserEventType.AdminProjectTransferRequestCanceled => "admin-project-transfer-request-canceled",
                UserEventType.AdminSamlIdpMaterialDeleted => "admin-saml-idp-material-deleted",
                UserEventType.AdminSamlIdpMaterialSet => "admin-saml-idp-material-set",
                UserEventType.AdminSamlLoginProviderChanged => "admin-saml-login-provider-changed",
                UserEventType.AdminSamlSpSigningKeyCreated => "admin-saml-sp-signing-key-created",
                UserEventType.AdminSamlSpSigningKeyUpdated => "admin-saml-sp-signing-key-updated",
                UserEventType.AdminSecondaryEmailAdded => "admin-secondary-email-added",
                UserEventType.AdminSecondaryEmailRemoved => "admin-secondary-email-removed",
                UserEventType.AdminTeamNameUpdate => "admin-team-name-update",
                UserEventType.AdminTeamSlugUpdate => "admin-team-slug-update",
                UserEventType.AdminUserDelete => "admin-user-delete",
                UserEventType.AdminUserPrimaryEmailUpdated => "admin-user-primary-email-updated",
                UserEventType.AdminUsernameUpdated => "admin-username-updated",
                UserEventType.AgenticProvisioningAccountBlocked => "agentic-provisioning-account-blocked",
                UserEventType.AgenticProvisioningAccountLinked => "agentic-provisioning-account-linked",
                UserEventType.AgenticProvisioningAccountRelinked => "agentic-provisioning-account-relinked",
                UserEventType.AgenticProvisioningAccountUnlinked => "agentic-provisioning-account-unlinked",
                UserEventType.AgenticProvisioningCredentialsRotated => "agentic-provisioning-credentials-rotated",
                UserEventType.AgenticProvisioningPlanChanged => "agentic-provisioning-plan-changed",
                UserEventType.AgenticProvisioningTeamCreated => "agentic-provisioning-team-created",
                UserEventType.AiAgentUsageBilling => "ai-agent-usage-billing",
                UserEventType.AiAgentUsageBillingConsent => "ai-agent-usage-billing-consent",
                UserEventType.AiAlertInvestigation => "ai-alert-investigation",
                UserEventType.AiCodeReview => "ai-code-review",
                UserEventType.AiCodeReviewScope => "ai-code-review-scope",
                UserEventType.AiGatewayAccessPolicyCreated => "ai-gateway-access-policy-created",
                UserEventType.AiGatewayAccessPolicyDeleted => "ai-gateway-access-policy-deleted",
                UserEventType.AiGatewayAccessPolicyMemberAdded => "ai-gateway-access-policy-member-added",
                UserEventType.AiGatewayAccessPolicyMemberRemoved => "ai-gateway-access-policy-member-removed",
                UserEventType.AiGatewayAccessPolicyUpdated => "ai-gateway-access-policy-updated",
                UserEventType.AiGatewayAiTracingRetentionUpdated => "ai-gateway-ai-tracing-retention-updated",
                UserEventType.AiGatewayApiKeyCreated => "ai-gateway-api-key-created",
                UserEventType.AiGatewayApiKeyDeleted => "ai-gateway-api-key-deleted",
                UserEventType.AiGatewayApiKeyQuotaUpdated => "ai-gateway-api-key-quota-updated",
                UserEventType.AiGatewayAutoReloadUpdated => "ai-gateway-auto-reload-updated",
                UserEventType.AiGatewayAutoRouterCreated => "ai-gateway-auto-router-created",
                UserEventType.AiGatewayAutoRouterDeleted => "ai-gateway-auto-router-deleted",
                UserEventType.AiGatewayAutoRouterUpdated => "ai-gateway-auto-router-updated",
                UserEventType.AiGatewayBudgetDefaultUpdated => "ai-gateway-budget-default-updated",
                UserEventType.AiGatewayByokCredentialCreated => "ai-gateway-byok-credential-created",
                UserEventType.AiGatewayByokCredentialDeleted => "ai-gateway-byok-credential-deleted",
                UserEventType.AiGatewayByokCredentialUpdated => "ai-gateway-byok-credential-updated",
                UserEventType.AiGatewayByokModelMappingsUpdated => "ai-gateway-byok-model-mappings-updated",
                UserEventType.AiGatewayCreditsPurchased => "ai-gateway-credits-purchased",
                UserEventType.AiGatewayGuardrailsUpdated => "ai-gateway-guardrails-updated",
                UserEventType.AiGatewayHeadquartersUpdated => "ai-gateway-headquarters-updated",
                UserEventType.AiGatewayHipaaComplianceToggled => "ai-gateway-hipaa-compliance-toggled",
                UserEventType.AiGatewayInferenceHooksConsentGiven => "ai-gateway-inference-hooks-consent-given",
                UserEventType.AiGatewayInferenceHooksEndpointUpdated => "ai-gateway-inference-hooks-endpoint-updated",
                UserEventType.AiGatewayInferenceHooksHeadersCleared => "ai-gateway-inference-hooks-headers-cleared",
                UserEventType.AiGatewayInferenceHooksHeadersUpdated => "ai-gateway-inference-hooks-headers-updated",
                UserEventType.AiGatewayInferenceHooksOptionChanged => "ai-gateway-inference-hooks-option-changed",
                UserEventType.AiGatewayInferenceHooksPreviousSigningSecretRetired => "ai-gateway-inference-hooks-previous-signing-secret-retired",
                UserEventType.AiGatewayInferenceHooksRemoved => "ai-gateway-inference-hooks-removed",
                UserEventType.AiGatewayInferenceHooksSettingsUpdated => "ai-gateway-inference-hooks-settings-updated",
                UserEventType.AiGatewayInferenceHooksSigningSecretCreated => "ai-gateway-inference-hooks-signing-secret-created",
                UserEventType.AiGatewayInferenceHooksSigningSecretRotated => "ai-gateway-inference-hooks-signing-secret-rotated",
                UserEventType.AiGatewayInferenceHooksToggled => "ai-gateway-inference-hooks-toggled",
                UserEventType.AiGatewayInferenceRegionsUpdated => "ai-gateway-inference-regions-updated",
                UserEventType.AiGatewayMemberBudgetChanges => "ai-gateway-member-budget-changes",
                UserEventType.AiGatewayModelAllowlistModelsUpdated => "ai-gateway-model-allowlist-models-updated",
                UserEventType.AiGatewayModelAllowlistToggled => "ai-gateway-model-allowlist-toggled",
                UserEventType.AiGatewayModelCatalogAlertSettingsUpdated => "ai-gateway-model-catalog-alert-settings-updated",
                UserEventType.AiGatewayPolicyOverrideUpdated => "ai-gateway-policy-override-updated",
                UserEventType.AiGatewayPrivateModelCreated => "ai-gateway-private-model-created",
                UserEventType.AiGatewayPrivateModelDeleted => "ai-gateway-private-model-deleted",
                UserEventType.AiGatewayPrivateModelUpdated => "ai-gateway-private-model-updated",
                UserEventType.AiGatewayPrivateProviderCreated => "ai-gateway-private-provider-created",
                UserEventType.AiGatewayPrivateProviderDeleted => "ai-gateway-private-provider-deleted",
                UserEventType.AiGatewayPrivateProviderUpdated => "ai-gateway-private-provider-updated",
                UserEventType.AiGatewayPromptTrainingOptOutToggled => "ai-gateway-prompt-training-opt-out-toggled",
                UserEventType.AiGatewayProviderAllowlistProvidersUpdated => "ai-gateway-provider-allowlist-providers-updated",
                UserEventType.AiGatewayProviderAllowlistToggled => "ai-gateway-provider-allowlist-toggled",
                UserEventType.AiGatewayRouterArchived => "ai-gateway-router-archived",
                UserEventType.AiGatewayRouterCreated => "ai-gateway-router-created",
                UserEventType.AiGatewayRouterDeleted => "ai-gateway-router-deleted",
                UserEventType.AiGatewayRouterRestored => "ai-gateway-router-restored",
                UserEventType.AiGatewayRouterUpdated => "ai-gateway-router-updated",
                UserEventType.AiGatewayRuleCreated => "ai-gateway-rule-created",
                UserEventType.AiGatewayRuleDeleted => "ai-gateway-rule-deleted",
                UserEventType.AiGatewayRuleUpdated => "ai-gateway-rule-updated",
                UserEventType.AiGatewayScopeBudgetUpdated => "ai-gateway-scope-budget-updated",
                UserEventType.AiGatewaySystemCredentialFallbackOptOutToggled => "ai-gateway-system-credential-fallback-opt-out-toggled",
                UserEventType.AiGatewayTranscriptsDefaultDisabled => "ai-gateway-transcripts-default-disabled",
                UserEventType.AiGatewayTranscriptsDefaultEnabled => "ai-gateway-transcripts-default-enabled",
                UserEventType.AiGatewayTranscriptsDisabled => "ai-gateway-transcripts-disabled",
                UserEventType.AiGatewayTranscriptsEnabled => "ai-gateway-transcripts-enabled",
                UserEventType.AiGatewayTranscriptsRetentionUpdated => "ai-gateway-transcripts-retention-updated",
                UserEventType.AiGatewayVirtualModelConfigArchived => "ai-gateway-virtual-model-config-archived",
                UserEventType.AiGatewayVirtualModelConfigCreated => "ai-gateway-virtual-model-config-created",
                UserEventType.AiGatewayVirtualModelConfigDeleted => "ai-gateway-virtual-model-config-deleted",
                UserEventType.AiGatewayVirtualModelConfigRestored => "ai-gateway-virtual-model-config-restored",
                UserEventType.AiGatewayVirtualModelConfigUpdated => "ai-gateway-virtual-model-config-updated",
                UserEventType.AiGatewayZeroDataRetentionToggled => "ai-gateway-zero-data-retention-toggled",
                UserEventType.AiOmniagent => "ai-omniagent",
                UserEventType.AiSecurityReview => "ai-security-review",
                UserEventType.AiVerification => "ai-verification",
                UserEventType.AlertGroupAcknowledged => "alert-group-acknowledged",
                UserEventType.AlertGroupDetected => "alert-group-detected",
                UserEventType.AlertGroupInvestigationCompleted => "alert-group-investigation-completed",
                UserEventType.AlertGroupInvestigationRequested => "alert-group-investigation-requested",
                UserEventType.AlertGroupMuteUpdated => "alert-group-mute-updated",
                UserEventType.AlertGroupMuted => "alert-group-muted",
                UserEventType.AlertGroupPublished => "alert-group-published",
                UserEventType.AlertGroupUnacknowledged => "alert-group-unacknowledged",
                UserEventType.AlertGroupUnmuted => "alert-group-unmuted",
                UserEventType.AlertInvestigationProjectAllowlistUpdated => "alert-investigation-project-allowlist-updated",
                UserEventType.AlertInvestigationSeverityScopeUpdated => "alert-investigation-severity-scope-updated",
                UserEventType.AlertResolved => "alert-resolved",
                UserEventType.AlertRuleCreated => "alert-rule-created",
                UserEventType.AlertRuleDeleted => "alert-rule-deleted",
                UserEventType.AlertRuleUpdated => "alert-rule-updated",
                UserEventType.Alias => "alias",
                UserEventType.AliasChown => "alias-chown",
                UserEventType.AliasDelete => "alias-delete",
                UserEventType.AliasInviteCreated => "alias-invite-created",
                UserEventType.AliasInviteJoined => "alias-invite-joined",
                UserEventType.AliasInviteRevoked => "alias-invite-revoked",
                UserEventType.AliasProtectionBypassCreated => "alias-protection-bypass-created",
                UserEventType.AliasProtectionBypassException => "alias-protection-bypass-exception",
                UserEventType.AliasProtectionBypassRead => "alias-protection-bypass-read",
                UserEventType.AliasProtectionBypassRegenerated => "alias-protection-bypass-regenerated",
                UserEventType.AliasProtectionBypassRevoked => "alias-protection-bypass-revoked",
                UserEventType.AliasSystem => "alias-system",
                UserEventType.AliasUserScopedAccessDenied => "alias-user-scoped-access-denied",
                UserEventType.AliasUserScopedAccessGranted => "alias-user-scoped-access-granted",
                UserEventType.AliasUserScopedAccessRequested => "alias-user-scoped-access-requested",
                UserEventType.AliasUserScopedAccessRevoked => "alias-user-scoped-access-revoked",
                UserEventType.AliasesAssigned => "aliases-assigned",
                UserEventType.ApiKeyUpdated => "api-key-updated",
                UserEventType.AttackModeDisabled => "attack-mode-disabled",
                UserEventType.AttackModeEnabled => "attack-mode-enabled",
                UserEventType.AuditLogExportDownloaded => "audit-log-export-downloaded",
                UserEventType.AuditLogExportRequested => "audit-log-export-requested",
                UserEventType.AuthorizationSessionCreated => "authorization-session-created",
                UserEventType.AuthorizationSessionRevoked => "authorization-session-revoked",
                UserEventType.AuthorizeGitDeployment => "authorize-git-deployment",
                UserEventType.AutoExposeSystemEnvs => "auto-expose-system-envs",
                UserEventType.AutomationApprovalChanged => "automation-approval-changed",
                UserEventType.Avatar => "avatar",
                UserEventType.BillingSettingsUpdated => "billing-settings-updated",
                UserEventType.BulkRedirectsSettingsUpdated => "bulk-redirects-settings-updated",
                UserEventType.BulkRedirectsVersionPromoted => "bulk-redirects-version-promoted",
                UserEventType.BulkRedirectsVersionRestored => "bulk-redirects-version-restored",
                UserEventType.Cert => "cert",
                UserEventType.CertAutorenew => "cert-autorenew",
                UserEventType.CertChown => "cert-chown",
                UserEventType.CertClone => "cert-clone",
                UserEventType.CertDelete => "cert-delete",
                UserEventType.CertRenew => "cert-renew",
                UserEventType.CertReplace => "cert-replace",
                UserEventType.CertSystemCreate => "cert-system-create",
                UserEventType.CodeOwnersAssumeOwners => "code-owners-assume-owners",
                UserEventType.CodeOwnersConfigUpdated => "code-owners-config-updated",
                UserEventType.ComplianceDocumentDownloaded => "compliance-document-downloaded",
                UserEventType.ComplianceDocumentPreviewed => "compliance-document-previewed",
                UserEventType.ComplianceDocumentsBulkDownloaded => "compliance-documents-bulk-downloaded",
                UserEventType.ConcurrentBuildsUpdate => "concurrent-builds-update",
                UserEventType.ConnectApproveConnectorRequest => "connect-approve-connector-request",
                UserEventType.ConnectAttachProject => "connect-attach-project",
                UserEventType.ConnectBitbucket => "connect-bitbucket",
                UserEventType.ConnectBitbucketApp => "connect-bitbucket-app",
                UserEventType.ConnectBrandingUpdated => "connect-branding-updated",
                UserEventType.ConnectCancelMcpEventSubscription => "connect-cancel-mcp-event-subscription",
                UserEventType.ConnectConfigurationCreated => "connect-configuration-created",
                UserEventType.ConnectConfigurationDeleted => "connect-configuration-deleted",
                UserEventType.ConnectConfigurationLinkUpdated => "connect-configuration-link-updated",
                UserEventType.ConnectConfigurationLinked => "connect-configuration-linked",
                UserEventType.ConnectConfigurationUnlinked => "connect-configuration-unlinked",
                UserEventType.ConnectConfigurationUpdated => "connect-configuration-updated",
                UserEventType.ConnectCreateConnector => "connect-create-connector",
                UserEventType.ConnectCreateMcpEventSubscription => "connect-create-mcp-event-subscription",
                UserEventType.ConnectDeleteConnector => "connect-delete-connector",
                UserEventType.ConnectDeleteConnectorRequest => "connect-delete-connector-request",
                UserEventType.ConnectDeleteInstallation => "connect-delete-installation",
                UserEventType.ConnectDetachProject => "connect-detach-project",
                UserEventType.ConnectGithub => "connect-github",
                UserEventType.ConnectGithubCustomHost => "connect-github-custom-host",
                UserEventType.ConnectGithubLimited => "connect-github-limited",
                UserEventType.ConnectGitlab => "connect-gitlab",
                UserEventType.ConnectGitlabApp => "connect-gitlab-app",
                UserEventType.ConnectImportTokens => "connect-import-tokens",
                UserEventType.ConnectProvisionConnectorRequest => "connect-provision-connector-request",
                UserEventType.ConnectRejectConnectorRequest => "connect-reject-connector-request",
                UserEventType.ConnectRevokeAllTokens => "connect-revoke-all-tokens",
                UserEventType.ConnectSubmitConnectorRequest => "connect-submit-connector-request",
                UserEventType.ConnectUpdateConnector => "connect-update-connector",
                UserEventType.ConnectUpdateConnectorRequest => "connect-update-connector-request",
                UserEventType.ConnectUpdateTriggerDestinations => "connect-update-trigger-destinations",
                UserEventType.ConnectUpsertInstallation => "connect-upsert-installation",
                UserEventType.ConnectWithdrawConnectorRequest => "connect-withdraw-connector-request",
                UserEventType.CustomAlertCreated => "custom-alert-created",
                UserEventType.CustomAlertDeleted => "custom-alert-deleted",
                UserEventType.CustomAlertUpdated => "custom-alert-updated",
                UserEventType.CustomEnvironmentsSettingsUpdated => "custom-environments-settings-updated",
                UserEventType.CustomMetricMetadataDeleted => "custom-metric-metadata-deleted",
                UserEventType.CustomMetricMetadataUpdated => "custom-metric-metadata-updated",
                UserEventType.CustomSuffixClear => "custom-suffix-clear",
                UserEventType.CustomSuffixDisable => "custom-suffix-disable",
                UserEventType.CustomSuffixEnable => "custom-suffix-enable",
                UserEventType.CustomSuffixPending => "custom-suffix-pending",
                UserEventType.CustomSuffixReady => "custom-suffix-ready",
                UserEventType.DefaultPasswordProtection => "default-password-protection",
                UserEventType.DefaultSsoProtection => "default-sso-protection",
                UserEventType.DeployHookCreated => "deploy-hook-created",
                UserEventType.DeployHookDeduped => "deploy-hook-deduped",
                UserEventType.DeployHookDeleted => "deploy-hook-deleted",
                UserEventType.DeployHookProcessed => "deploy-hook-processed",
                UserEventType.Deployment => "deployment",
                UserEventType.DeploymentCheckCreated => "deployment-check-created",
                UserEventType.DeploymentCheckDeleted => "deployment-check-deleted",
                UserEventType.DeploymentCheckUpdated => "deployment-check-updated",
                UserEventType.DeploymentChown => "deployment-chown",
                UserEventType.DeploymentCreationBlocked => "deployment-creation-blocked",
                UserEventType.DeploymentDelete => "deployment-delete",
                UserEventType.DeploymentPolicyBlocked => "deployment-policy-blocked",
                UserEventType.DeploymentProtectionAccessRequests => "deployment-protection-access-requests",
                UserEventType.DeploymentUndeleted => "deployment-undeleted",
                UserEventType.DisabledIntegrationInstallationRemoved => "disabled-integration-installation-removed",
                UserEventType.DisconnectBitbucketApp => "disconnect-bitbucket-app",
                UserEventType.DisconnectEntire => "disconnect-entire",
                UserEventType.DisconnectEntireInstallation => "disconnect-entire-installation",
                UserEventType.DisconnectGithub => "disconnect-github",
                UserEventType.DisconnectGithubCustomHost => "disconnect-github-custom-host",
                UserEventType.DisconnectGithubLimited => "disconnect-github-limited",
                UserEventType.DisconnectGitlabApp => "disconnect-gitlab-app",
                UserEventType.DnsAdd => "dns-add",
                UserEventType.DnsDelete => "dns-delete",
                UserEventType.DnsRecordInternal => "dns-record-internal",
                UserEventType.DnsUpdate => "dns-update",
                UserEventType.DnsZonefileImport => "dns-zonefile-import",
                UserEventType.Domain => "domain",
                UserEventType.DomainBuy => "domain-buy",
                UserEventType.DomainCdn => "domain-cdn",
                UserEventType.DomainChown => "domain-chown",
                UserEventType.DomainCustomNsChange => "domain-custom-ns-change",
                UserEventType.DomainDelegated => "domain-delegated",
                UserEventType.DomainDelete => "domain-delete",
                UserEventType.DomainEchChange => "domain-ech-change",
                UserEventType.DomainMoveIn => "domain-move-in",
                UserEventType.DomainMoveOut => "domain-move-out",
                UserEventType.DomainMoveOutRequestSent => "domain-move-out-request-sent",
                UserEventType.DomainRenewChange => "domain-renew-change",
                UserEventType.DomainServiceTypeUpdated => "domain-service-type-updated",
                UserEventType.DomainTransferIn => "domain-transfer-in",
                UserEventType.DomainTransferInCanceled => "domain-transfer-in-canceled",
                UserEventType.DomainTransferInCompleted => "domain-transfer-in-completed",
                UserEventType.DomainZoneChange => "domain-zone-change",
                UserEventType.DomainZoneChangeInternal => "domain-zone-change-internal",
                UserEventType.DrainCreated => "drain-created",
                UserEventType.DrainDeleted => "drain-deleted",
                UserEventType.DrainDisabled => "drain-disabled",
                UserEventType.DrainEnabled => "drain-enabled",
                UserEventType.DrainUpdated => "drain-updated",
                UserEventType.DriveCreated => "drive-created",
                UserEventType.DriveDeleted => "drive-deleted",
                UserEventType.DriveSnapshotCreated => "drive-snapshot-created",
                UserEventType.DriveSnapshotDeleted => "drive-snapshot-deleted",
                UserEventType.EdgeCacheDangerouslyDeleteBySrcImages => "edge-cache-dangerously-delete-by-src-images",
                UserEventType.EdgeCacheDangerouslyDeleteByTags => "edge-cache-dangerously-delete-by-tags",
                UserEventType.EdgeCacheDangerouslyDeleteImmutableStatic => "edge-cache-dangerously-delete-immutable-static",
                UserEventType.EdgeCacheInvalidateBySrcImages => "edge-cache-invalidate-by-src-images",
                UserEventType.EdgeCacheInvalidateByTags => "edge-cache-invalidate-by-tags",
                UserEventType.EdgeCachePurgeAll => "edge-cache-purge-all",
                UserEventType.EdgeCacheRollbackPurge => "edge-cache-rollback-purge",
                UserEventType.EdgeConfigBackupRestored => "edge-config-backup-restored",
                UserEventType.EdgeConfigCreated => "edge-config-created",
                UserEventType.EdgeConfigDeleted => "edge-config-deleted",
                UserEventType.EdgeConfigItemsUpdated => "edge-config-items-updated",
                UserEventType.EdgeConfigSchemaDeleted => "edge-config-schema-deleted",
                UserEventType.EdgeConfigSchemaUpdated => "edge-config-schema-updated",
                UserEventType.EdgeConfigTokenCreated => "edge-config-token-created",
                UserEventType.EdgeConfigTokenDeleted => "edge-config-token-deleted",
                UserEventType.EdgeConfigTransferIn => "edge-config-transfer-in",
                UserEventType.EdgeConfigTransferOut => "edge-config-transfer-out",
                UserEventType.EdgeConfigUpdated => "edge-config-updated",
                UserEventType.Email => "email",
                UserEventType.EmailNotificationRuleRemoved => "email-notification-rule-removed",
                UserEventType.EmailNotificationRuleUpdated => "email-notification-rule-updated",
                UserEventType.EmuMemberRemovedUnverifiedDomain => "emu-member-removed-unverified-domain",
                UserEventType.EnforceDisjunctiveProductionSecrets => "enforce-disjunctive-production-secrets",
                UserEventType.EnforceSensitiveEnvironmentVariables => "enforce-sensitive-environment-variables",
                UserEventType.EnvVariableAdd => "env-variable-add",
                UserEventType.EnvVariableDelete => "env-variable-delete",
                UserEventType.EnvVariableEdit => "env-variable-edit",
                UserEventType.EnvVariableMasked => "env-variable-masked",
                UserEventType.EnvVariableRead => "env-variable-read",
                UserEventType.EnvVariableRead_cli_dev => "env-variable-read:cli:dev",
                UserEventType.EnvVariableRead_cli_env_add => "env-variable-read:cli:env:add",
                UserEventType.EnvVariableRead_cli_env_ls => "env-variable-read:cli:env:ls",
                UserEventType.EnvVariableRead_cli_env_pull => "env-variable-read:cli:env:pull",
                UserEventType.EnvVariableRead_cli_env_rm => "env-variable-read:cli:env:rm",
                UserEventType.EnvVariableRead_cli_pull => "env-variable-read:cli:pull",
                UserEventType.EnvVariableRead_unknownSource => "env-variable-read:unknown-source",
                UserEventType.EnvVariableRead_v0_env_pull => "env-variable-read:v0:env:pull",
                UserEventType.EnvVariableRotated => "env-variable-rotated",
                UserEventType.ExperimentCreated => "experiment-created",
                UserEventType.ExperimentDeleted => "experiment-deleted",
                UserEventType.ExperimentTransitioned => "experiment-transitioned",
                UserEventType.ExperimentUpdated => "experiment-updated",
                UserEventType.FirewallBypassCreated => "firewall-bypass-created",
                UserEventType.FirewallBypassDeleted => "firewall-bypass-deleted",
                UserEventType.FirewallConditionalBypassCreated => "firewall-conditional-bypass-created",
                UserEventType.FirewallConditionalBypassDeleted => "firewall-conditional-bypass-deleted",
                UserEventType.FirewallConditionalBypassUpdated => "firewall-conditional-bypass-updated",
                UserEventType.FirewallConfigModified => "firewall-config-modified",
                UserEventType.FirewallConfigPromoted => "firewall-config-promoted",
                UserEventType.FirewallConfigRemoved => "firewall-config-removed",
                UserEventType.FirewallManagedRulegroupUpdated => "firewall-managed-rulegroup-updated",
                UserEventType.FirewallManagedRulesetUpdated => "firewall-managed-ruleset-updated",
                UserEventType.Flag => "flag",
                UserEventType.FlagArchived => "flag-archived",
                UserEventType.FlagCreated => "flag-created",
                UserEventType.FlagDeleted => "flag-deleted",
                UserEventType.FlagUnarchived => "flag-unarchived",
                UserEventType.FlagUpdated => "flag-updated",
                UserEventType.FlagsConnectionCreated => "flags-connection-created",
                UserEventType.FlagsConnectionDeleted => "flags-connection-deleted",
                UserEventType.FlagsExplorerSubscription => "flags-explorer-subscription",
                UserEventType.FlagsLayerCreated => "flags-layer-created",
                UserEventType.FlagsLayerDeleted => "flags-layer-deleted",
                UserEventType.FlagsLayerUpdated => "flags-layer-updated",
                UserEventType.FlagsOverridesSigned => "flags-overrides-signed",
                UserEventType.FlagsSdkKey => "flags-sdk-key",
                UserEventType.FlagsSdkKeyAdded => "flags-sdk-key-added",
                UserEventType.FlagsSdkKeyDeleted => "flags-sdk-key-deleted",
                UserEventType.FlagsSdkKeyRead => "flags-sdk-key-read",
                UserEventType.FlagsSegment => "flags-segment",
                UserEventType.FlagsSettings => "flags-settings",
                UserEventType.FlagsTransferred => "flags-transferred",
                UserEventType.FlatRateCdnAutoUpgradeConsent => "flat-rate-cdn-auto-upgrade-consent",
                UserEventType.FlatRateCdnMigrationOptOut => "flat-rate-cdn-migration-opt-out",
                UserEventType.GitIntegrationRepoPush => "git-integration-repo-push",
                UserEventType.GitRepositoryClaimUpdated => "git-repository-claim-updated",
                UserEventType.GitAccountIntegrationLinkAdded => "git_account_integration_link_added",
                UserEventType.GlobalConfigBackupRestored => "global-config-backup-restored",
                UserEventType.GlobalConfigCreated => "global-config-created",
                UserEventType.GlobalConfigDeleted => "global-config-deleted",
                UserEventType.GlobalConfigItemsUpdated => "global-config-items-updated",
                UserEventType.GlobalConfigSchemaDeleted => "global-config-schema-deleted",
                UserEventType.GlobalConfigSchemaUpdated => "global-config-schema-updated",
                UserEventType.GlobalConfigTokenCreated => "global-config-token-created",
                UserEventType.GlobalConfigTokenDeleted => "global-config-token-deleted",
                UserEventType.GlobalConfigTransferIn => "global-config-transfer-in",
                UserEventType.GlobalConfigTransferOut => "global-config-transfer-out",
                UserEventType.GlobalConfigUpdated => "global-config-updated",
                UserEventType.InstantRollbackCreated => "instant-rollback-created",
                UserEventType.IntegrationAccessTokenSettingsUpdated => "integration-access-token-settings-updated",
                UserEventType.IntegrationConfigurationCredentialRevoked => "integration-configuration-credential-revoked",
                UserEventType.IntegrationConfigurationCredentialRotated => "integration-configuration-credential-rotated",
                UserEventType.IntegrationConfigurationOwnerChanged => "integration-configuration-owner-changed",
                UserEventType.IntegrationConfigurationScopeChangeConfirmed => "integration-configuration-scope-change-confirmed",
                UserEventType.IntegrationConfigurationTransferInSuccess => "integration-configuration-transfer-in-success",
                UserEventType.IntegrationConfigurationTransferOutSuccess => "integration-configuration-transfer-out-success",
                UserEventType.IntegrationConfigurationsDisabled => "integration-configurations-disabled",
                UserEventType.IntegrationInstallationBillingPlanUpdated => "integration-installation-billing-plan-updated",
                UserEventType.IntegrationInstallationCompleted => "integration-installation-completed",
                UserEventType.IntegrationInstallationPermissionUpdated => "integration-installation-permission-updated",
                UserEventType.IntegrationInstallationRemoved => "integration-installation-removed",
                UserEventType.IntegrationPreviousSecretRevoked => "integration-previous-secret-revoked",
                UserEventType.IntegrationResourceRedisCommandExecuted => "integration-resource-redis-command-executed",
                UserEventType.IntegrationResourceSqlQueryExecuted => "integration-resource-sql-query-executed",
                UserEventType.IntegrationResourceTokenMinted => "integration-resource-token-minted",
                UserEventType.IntegrationResourceTokenRotationPolicyUpdated => "integration-resource-token-rotation-policy-updated",
                UserEventType.IntegrationResourceTokenSigningKeyActivated => "integration-resource-token-signing-key-activated",
                UserEventType.IntegrationResourceTokenSigningKeyRotated => "integration-resource-token-signing-key-rotated",
                UserEventType.IntegrationScopeChanged => "integration-scope-changed",
                UserEventType.IntegrationSecretRotated => "integration-secret-rotated",
                UserEventType.InvoiceModified => "invoice-modified",
                UserEventType.InvoiceRefunded => "invoice-refunded",
                UserEventType.InvoiceReissued => "invoice-reissued",
                UserEventType.KmsIssuerCreated => "kms-issuer-created",
                UserEventType.KmsIssuerDeleted => "kms-issuer-deleted",
                UserEventType.KmsIssuerKeyActivated => "kms-issuer-key-activated",
                UserEventType.KmsIssuerKeyCreated => "kms-issuer-key-created",
                UserEventType.KmsIssuerKeyRevoked => "kms-issuer-key-revoked",
                UserEventType.KmsIssuerKeyRotated => "kms-issuer-key-rotated",
                UserEventType.KmsIssuerPolicyCreated => "kms-issuer-policy-created",
                UserEventType.KmsIssuerPolicyDeleted => "kms-issuer-policy-deleted",
                UserEventType.KmsIssuerPolicyUpdated => "kms-issuer-policy-updated",
                UserEventType.KmsIssuerUpdated => "kms-issuer-updated",
                UserEventType.LogDrainCreated => "log-drain-created",
                UserEventType.LogDrainDeleted => "log-drain-deleted",
                UserEventType.LogDrainDisabled => "log-drain-disabled",
                UserEventType.LogDrainEnabled => "log-drain-enabled",
                UserEventType.Login => "login",
                UserEventType.LoginConnectionLinked => "login-connection-linked",
                UserEventType.LoginConnectionUnlinked => "login-connection-unlinked",
                UserEventType.ManagedProjectConfigUpdated => "managed-project-config-updated",
                UserEventType.ManagedProjectRequestTokenCreated => "managed-project-request-token-created",
                UserEventType.ManualDeploymentPromotionCreated => "manual-deployment-promotion-created",
                UserEventType.MarketplaceAutoCardCollectionUpdated => "marketplace-auto-card-collection-updated",
                UserEventType.MarketplaceBillingCollectionUpdated => "marketplace-billing-collection-updated",
                UserEventType.MarketplaceFlexCommitOptIn => "marketplace-flex-commit-opt-in",
                UserEventType.MarketplaceIntegrationAllowlistUpdated => "marketplace-integration-allowlist-updated",
                UserEventType.MessageboardChannelCreated => "messageboard-channel-created",
                UserEventType.MessageboardChannelUpdated => "messageboard-channel-updated",
                UserEventType.MessageboardCreated => "messageboard-created",
                UserEventType.MessageboardDeleted => "messageboard-deleted",
                UserEventType.MessageboardGrantCreated => "messageboard-grant-created",
                UserEventType.MessageboardGrantRevoked => "messageboard-grant-revoked",
                UserEventType.MessageboardGrantUpdated => "messageboard-grant-updated",
                UserEventType.MessageboardPrivateChannelCreated => "messageboard-private-channel-created",
                UserEventType.MessageboardPrivateChannelUpdated => "messageboard-private-channel-updated",
                UserEventType.MessageboardPrivateCreated => "messageboard-private-created",
                UserEventType.MessageboardPrivateDeleted => "messageboard-private-deleted",
                UserEventType.MessageboardPrivateGrantCreated => "messageboard-private-grant-created",
                UserEventType.MessageboardPrivateGrantRevoked => "messageboard-private-grant-revoked",
                UserEventType.MessageboardPrivateGrantUpdated => "messageboard-private-grant-updated",
                UserEventType.MessageboardPrivateProjectGranted => "messageboard-private-project-granted",
                UserEventType.MessageboardPrivateProjectRevoked => "messageboard-private-project-revoked",
                UserEventType.MessageboardPrivateRestored => "messageboard-private-restored",
                UserEventType.MessageboardPrivateSyncCreated => "messageboard-private-sync-created",
                UserEventType.MessageboardPrivateSyncRemoved => "messageboard-private-sync-removed",
                UserEventType.MessageboardPrivateUpdated => "messageboard-private-updated",
                UserEventType.MessageboardProjectChannelCreated => "messageboard-project-channel-created",
                UserEventType.MessageboardProjectCreated => "messageboard-project-created",
                UserEventType.MessageboardProjectGranted => "messageboard-project-granted",
                UserEventType.MessageboardProjectPrivateChannelCreated => "messageboard-project-private-channel-created",
                UserEventType.MessageboardProjectRevoked => "messageboard-project-revoked",
                UserEventType.MessageboardRestored => "messageboard-restored",
                UserEventType.MessageboardSchemaRegistered => "messageboard-schema-registered",
                UserEventType.MessageboardSyncCreated => "messageboard-sync-created",
                UserEventType.MessageboardSyncRemoved => "messageboard-sync-removed",
                UserEventType.MessageboardUpdated => "messageboard-updated",
                UserEventType.MessageboardVisibilityUpdated => "messageboard-visibility-updated",
                UserEventType.MicrofrontendGroupAdded => "microfrontend-group-added",
                UserEventType.MicrofrontendGroupDeleted => "microfrontend-group-deleted",
                UserEventType.MicrofrontendGroupUpdated => "microfrontend-group-updated",
                UserEventType.MicrofrontendProjectAddedToGroup => "microfrontend-project-added-to-group",
                UserEventType.MicrofrontendProjectRemovedFromGroup => "microfrontend-project-removed-from-group",
                UserEventType.MicrofrontendProjectUpdated => "microfrontend-project-updated",
                UserEventType.MonitoringAlertUpdated => "monitoring-alert-updated",
                UserEventType.MonitoringDisabled => "monitoring-disabled",
                UserEventType.MonitoringEnabled => "monitoring-enabled",
                UserEventType.OauthAppConnectionCreated => "oauth-app-connection-created",
                UserEventType.OauthAppConnectionRemoved => "oauth-app-connection-removed",
                UserEventType.OauthAppConnectionUpdated => "oauth-app-connection-updated",
                UserEventType.OauthAppCreated => "oauth-app-created",
                UserEventType.OauthAppDeleted => "oauth-app-deleted",
                UserEventType.OauthAppSecretDeleted => "oauth-app-secret-deleted",
                UserEventType.OauthAppSecretGenerated => "oauth-app-secret-generated",
                UserEventType.OauthAppTokenCreated => "oauth-app-token-created",
                UserEventType.OauthAppUpdated => "oauth-app-updated",
                UserEventType.ObservabilityDisabled => "observability-disabled",
                UserEventType.ObservabilityEnabled => "observability-enabled",
                UserEventType.ObservabilityPlusProjectDisabled => "observability-plus-project-disabled",
                UserEventType.ObservabilityPlusProjectEnabled => "observability-plus-project-enabled",
                UserEventType.OidcPolicyCreated => "oidc-policy-created",
                UserEventType.OidcPolicyDeleted => "oidc-policy-deleted",
                UserEventType.OidcPolicyUpdated => "oidc-policy-updated",
                UserEventType.OidcPolicyUsedToObtainAppToken => "oidc-policy-used-to-obtain-app-token",
                UserEventType.OrgFirewallConfigModified => "org-firewall-config-modified",
                UserEventType.OrgFirewallConfigPromoted => "org-firewall-config-promoted",
                UserEventType.OrganizationAdminGrant => "organization-admin-grant",
                UserEventType.OrganizationAdminInviteRevoked => "organization-admin-invite-revoked",
                UserEventType.OrganizationAdminRemoved => "organization-admin-removed",
                UserEventType.OrganizationAvatarUpdate => "organization-avatar-update",
                UserEventType.OrganizationCreate => "organization-create",
                UserEventType.OrganizationDelete => "organization-delete",
                UserEventType.OrganizationDomainVerificationCreated => "organization-domain-verification-created",
                UserEventType.OrganizationDomainVerificationDeleted => "organization-domain-verification-deleted",
                UserEventType.OrganizationDomainVerificationVerified => "organization-domain-verification-verified",
                UserEventType.OrganizationDsyncActivate => "organization-dsync-activate",
                UserEventType.OrganizationDsyncDelete => "organization-dsync-delete",
                UserEventType.OrganizationDsyncGroupDelete => "organization-dsync-group-delete",
                UserEventType.OrganizationDsyncGroupUpsert => "organization-dsync-group-upsert",
                UserEventType.OrganizationDsyncSyncStart => "organization-dsync-sync-start",
                UserEventType.OrganizationEmuDomainsMerged => "organization-emu-domains-merged",
                UserEventType.OrganizationEmuTeamUpdated => "organization-emu-team-updated",
                UserEventType.OrganizationEmuUpdated => "organization-emu-updated",
                UserEventType.OrganizationMfaUpdated => "organization-mfa-updated",
                UserEventType.OrganizationNameUpdate => "organization-name-update",
                UserEventType.OrganizationSlugUpdate => "organization-slug-update",
                UserEventType.OrganizationSsoAdopted => "organization-sso-adopted",
                UserEventType.OrganizationSsoDeleted => "organization-sso-deleted",
                UserEventType.OrganizationSsoEnforced => "organization-sso-enforced",
                UserEventType.OrganizationSsoNewTeamsUpdate => "organization-sso-new-teams-update",
                UserEventType.OrganizationTeamAdd => "organization-team-add",
                UserEventType.OrganizationTeamCreate => "organization-team-create",
                UserEventType.OrganizationTeamDelete => "organization-team-delete",
                UserEventType.OrganizationTeamDsyncUpdate => "organization-team-dsync-update",
                UserEventType.OrganizationTeamSsoUpdate => "organization-team-sso-update",
                UserEventType.OrganizationUpdateAccountFlowDismissed => "organization-update-account-flow-dismissed",
                UserEventType.OrganizationUpdateAccountFlowTriggered => "organization-update-account-flow-triggered",
                UserEventType.OwnerBlocked => "owner-blocked",
                UserEventType.OwnerSoftBlocked => "owner-soft-blocked",
                UserEventType.OwnerSoftUnblocked => "owner-soft-unblocked",
                UserEventType.OwnerUnblocked => "owner-unblocked",
                UserEventType.PageIntegrityConfigUpdated => "page-integrity-config-updated",
                UserEventType.PageIntegrityHeaderApproved => "page-integrity-header-approved",
                UserEventType.PageIntegrityHeaderRejected => "page-integrity-header-rejected",
                UserEventType.PageIntegrityInventoryCleared => "page-integrity-inventory-cleared",
                UserEventType.PageIntegrityResourceApproved => "page-integrity-resource-approved",
                UserEventType.PageIntegrityResourceDeleted => "page-integrity-resource-deleted",
                UserEventType.PageIntegrityResourceRejected => "page-integrity-resource-rejected",
                UserEventType.PageIntegrityScriptApprovalRuleCreated => "page-integrity-script-approval-rule-created",
                UserEventType.PageIntegrityScriptApprovalRuleDeleted => "page-integrity-script-approval-rule-deleted",
                UserEventType.PasskeyCreated => "passkey-created",
                UserEventType.PasskeyDeleted => "passkey-deleted",
                UserEventType.PasskeyUpdated => "passkey-updated",
                UserEventType.PassportAccessGranted => "passport-access-granted",
                UserEventType.PasswordProtectionDisabled => "password-protection-disabled",
                UserEventType.PasswordProtectionEnabled => "password-protection-enabled",
                UserEventType.PaymentMethodAdded => "payment-method-added",
                UserEventType.PaymentMethodDefaultUpdated => "payment-method-default-updated",
                UserEventType.PaymentMethodRemoved => "payment-method-removed",
                UserEventType.PerimeterCreated => "perimeter-created",
                UserEventType.PerimeterDeleted => "perimeter-deleted",
                UserEventType.PerimeterRenamed => "perimeter-renamed",
                UserEventType.PerimeterRolledBack => "perimeter-rolled-back",
                UserEventType.PerimeterUpdated => "perimeter-updated",
                UserEventType.Plan => "plan",
                UserEventType.PlanCancelationScheduled => "plan-cancelation-scheduled",
                UserEventType.PlanCancelationUnscheduled => "plan-cancelation-unscheduled",
                UserEventType.PreviewDeploymentSuffixDisabled => "preview-deployment-suffix-disabled",
                UserEventType.PreviewDeploymentSuffixEnabled => "preview-deployment-suffix-enabled",
                UserEventType.PreviewDeploymentSuffixUpdate => "preview-deployment-suffix-update",
                UserEventType.PrivatelinkEndpointCreated => "privatelink-endpoint-created",
                UserEventType.PrivatelinkEndpointDeleted => "privatelink-endpoint-deleted",
                UserEventType.PrivatelinkEndpointReconciled => "privatelink-endpoint-reconciled",
                UserEventType.PrivatelinkEndpointUpdated => "privatelink-endpoint-updated",
                UserEventType.ProductPaused => "product-paused",
                UserEventType.ProductResumed => "product-resumed",
                UserEventType.ProductionBranchUpdated => "production-branch-updated",
                UserEventType.ProjectAddAlias => "project-add-alias",
                UserEventType.ProjectAddRedirect => "project-add-redirect",
                UserEventType.ProjectAffectedProjectsDeploymentsUpdated => "project-affected-projects-deployments-updated",
                UserEventType.ProjectAliasConfiguredChange => "project-alias-configured-change",
                UserEventType.ProjectAnalyticsDisabled => "project-analytics-disabled",
                UserEventType.ProjectAnalyticsEnabled => "project-analytics-enabled",
                UserEventType.ProjectAutoAssignCustomProductionDomainsUpdated => "project-auto-assign-custom-production-domains-updated",
                UserEventType.ProjectAutomationBypass => "project-automation-bypass",
                UserEventType.ProjectAvatarDarkModeUpdate => "project-avatar-dark-mode-update",
                UserEventType.ProjectAvatarUpdate => "project-avatar-update",
                UserEventType.ProjectBuildCommandUpdated => "project-build-command-updated",
                UserEventType.ProjectBuildLogsAndSourceProtectionUpdated => "project-build-logs-and-source-protection-updated",
                UserEventType.ProjectBuildMachineArchitectureUpdated => "project-build-machine-architecture-updated",
                UserEventType.ProjectBuildMachineUpdated => "project-build-machine-updated",
                UserEventType.ProjectCardWidgetPreferenceUpdated => "project-card-widget-preference-updated",
                UserEventType.ProjectClientCertDelete => "project-client-cert-delete",
                UserEventType.ProjectClientCertUpload => "project-client-cert-upload",
                UserEventType.ProjectConnectConfigurations => "project-connect-configurations",
                UserEventType.ProjectConsolidatedGitCommitStatusUpdated => "project-consolidated-git-commit-status-updated",
                UserEventType.ProjectCreated => "project-created",
                UserEventType.ProjectCronJobsToggled => "project-cron-jobs-toggled",
                UserEventType.ProjectCustomEnvironmentCreated => "project-custom-environment-created",
                UserEventType.ProjectCustomEnvironmentDeleted => "project-custom-environment-deleted",
                UserEventType.ProjectCustomEnvironmentSchedulesDefaultUpdated => "project-custom-environment-schedules-default-updated",
                UserEventType.ProjectCustomEnvironmentUpdated => "project-custom-environment-updated",
                UserEventType.ProjectCustomerSuccessCodeVisibilityUpdated => "project-customer-success-code-visibility-updated",
                UserEventType.ProjectDelete => "project-delete",
                UserEventType.ProjectDeploymentPolicyUpdated => "project-deployment-policy-updated",
                UserEventType.ProjectDeploymentRetentionUpdated => "project-deployment-retention-updated",
                UserEventType.ProjectDirectoryListing => "project-directory-listing",
                UserEventType.ProjectDomainDeleted => "project-domain-deleted",
                UserEventType.ProjectDomainMoved => "project-domain-moved",
                UserEventType.ProjectDomainUnverified => "project-domain-unverified",
                UserEventType.ProjectDomainUpdated => "project-domain-updated",
                UserEventType.ProjectDomainVerified => "project-domain-verified",
                UserEventType.ProjectElasticConcurrencyUpdated => "project-elastic-concurrency-updated",
                UserEventType.ProjectExpirationLocked => "project-expiration-locked",
                UserEventType.ProjectExpirationReached => "project-expiration-reached",
                UserEventType.ProjectExpirationRemoved => "project-expiration-removed",
                UserEventType.ProjectExpirationScheduled => "project-expiration-scheduled",
                UserEventType.ProjectExpirationUnlocked => "project-expiration-unlocked",
                UserEventType.ProjectExternalRewriteCachingUpdated => "project-external-rewrite-caching-updated",
                UserEventType.ProjectFrameworkUpdated => "project-framework-updated",
                UserEventType.ProjectFunctionCpuMemory => "project-function-cpu-memory",
                UserEventType.ProjectFunctionFailover => "project-function-failover",
                UserEventType.ProjectFunctionMaxDuration => "project-function-max-duration",
                UserEventType.ProjectFunctionRegions => "project-function-regions",
                UserEventType.ProjectFunctionsBetaUpdated => "project-functions-beta-updated",
                UserEventType.ProjectFunctionsFluidDisabled => "project-functions-fluid-disabled",
                UserEventType.ProjectFunctionsFluidEnabled => "project-functions-fluid-enabled",
                UserEventType.ProjectGitCommitCommentsToggled => "project-git-commit-comments-toggled",
                UserEventType.ProjectGitCommitStatusToggled => "project-git-commit-status-toggled",
                UserEventType.ProjectGitCreateDeploymentsToggled => "project-git-create-deployments-toggled",
                UserEventType.ProjectGitCredentialAttestationCreated => "project-git-credential-attestation-created",
                UserEventType.ProjectGitCredentialAttestationDeleted => "project-git-credential-attestation-deleted",
                UserEventType.ProjectGitCredentialBoundCreated => "project-git-credential-bound-created",
                UserEventType.ProjectGitCredentialBoundDeleted => "project-git-credential-bound-deleted",
                UserEventType.ProjectGitCredentialBoundUpdated => "project-git-credential-bound-updated",
                UserEventType.ProjectGitCredentialGrantAttestationRevoked => "project-git-credential-grant-attestation-revoked",
                UserEventType.ProjectGitCredentialGrantAttested => "project-git-credential-grant-attested",
                UserEventType.ProjectGitCredentialGrantCreated => "project-git-credential-grant-created",
                UserEventType.ProjectGitCredentialGrantDeleted => "project-git-credential-grant-deleted",
                UserEventType.ProjectGitCredentialGrantUpdated => "project-git-credential-grant-updated",
                UserEventType.ProjectGitCredentialTokenMinted => "project-git-credential-token-minted",
                UserEventType.ProjectGitForkProtectionUpdated => "project-git-fork-protection-updated",
                UserEventType.ProjectGitLfsToggled => "project-git-lfs-toggled",
                UserEventType.ProjectGitPrCommentsToggled => "project-git-pr-comments-toggled",
                UserEventType.ProjectGitRepositoryConnected => "project-git-repository-connected",
                UserEventType.ProjectGitRepositoryDisconnected => "project-git-repository-disconnected",
                UserEventType.ProjectGitRepositoryDispatchEventsToggled => "project-git-repository-dispatch-events-toggled",
                UserEventType.ProjectGitRequireVerifiedCommitsToggled => "project-git-require-verified-commits-toggled",
                UserEventType.ProjectIgnoredBuildStepUpdated => "project-ignored-build-step-updated",
                UserEventType.ProjectInstallCommandUpdated => "project-install-command-updated",
                UserEventType.ProjectMemberAdded => "project-member-added",
                UserEventType.ProjectMemberInvited => "project-member-invited",
                UserEventType.ProjectMemberRemoved => "project-member-removed",
                UserEventType.ProjectMemberRemovedBatch => "project-member-removed-batch",
                UserEventType.ProjectMemberUpdated => "project-member-updated",
                UserEventType.ProjectMoveInSuccess => "project-move-in-success",
                UserEventType.ProjectMoveOutFailed => "project-move-out-failed",
                UserEventType.ProjectMoveOutStarted => "project-move-out-started",
                UserEventType.ProjectMoveOutSuccess => "project-move-out-success",
                UserEventType.ProjectName => "project-name",
                UserEventType.ProjectNodeVersionUpdated => "project-node-version-updated",
                UserEventType.ProjectOidcIssuerModeUpdated => "project-oidc-issuer-mode-updated",
                UserEventType.ProjectOidcTokenCreated => "project-oidc-token-created",
                UserEventType.ProjectOptionsAllowlist => "project-options-allowlist",
                UserEventType.ProjectOutputDirectoryUpdated => "project-output-directory-updated",
                UserEventType.ProjectPassportUpdated => "project-passport-updated",
                UserEventType.ProjectPasswordProtection => "project-password-protection",
                UserEventType.ProjectPaused => "project-paused",
                UserEventType.ProjectPerimetersUpdated => "project-perimeters-updated",
                UserEventType.ProjectPreviewDeploymentSuffix => "project-preview-deployment-suffix",
                UserEventType.ProjectPreviewEnvironmentBranchTrackingUpdated => "project-preview-environment-branch-tracking-updated",
                UserEventType.ProjectPrioritizeProductionBuildsUpdated => "project-prioritize-production-builds-updated",
                UserEventType.ProjectProgramEnrollmentChanged => "project-program-enrollment-changed",
                UserEventType.ProjectProtectedSourcemapsUpdated => "project-protected-sourcemaps-updated",
                UserEventType.ProjectRemoveVercelRequestHeadersUpdated => "project-remove-vercel-request-headers-updated",
                UserEventType.ProjectRollbackDescriptionUpdated => "project-rollback-description-updated",
                UserEventType.ProjectRollingReleaseAborted => "project-rolling-release-aborted",
                UserEventType.ProjectRollingReleaseApproved => "project-rolling-release-approved",
                UserEventType.ProjectRollingReleaseCompleted => "project-rolling-release-completed",
                UserEventType.ProjectRollingReleaseConfigured => "project-rolling-release-configured",
                UserEventType.ProjectRollingReleaseContinued => "project-rolling-release-continued",
                UserEventType.ProjectRollingReleaseDisabled => "project-rolling-release-disabled",
                UserEventType.ProjectRollingReleaseEnabled => "project-rolling-release-enabled",
                UserEventType.ProjectRollingReleasePaused => "project-rolling-release-paused",
                UserEventType.ProjectRollingReleaseStarted => "project-rolling-release-started",
                UserEventType.ProjectRollingReleaseTimer => "project-rolling-release-timer",
                UserEventType.ProjectRootDirectoryUpdated => "project-root-directory-updated",
                UserEventType.ProjectRoutesVersionPromoted => "project-routes-version-promoted",
                UserEventType.ProjectRoutesVersionRestored => "project-routes-version-restored",
                UserEventType.ProjectSandboxConfigUpdated => "project-sandbox-config-updated",
                UserEventType.ProjectSandboxUrlProtectionUpdated => "project-sandbox-url-protection-updated",
                UserEventType.ProjectSkewProtectionAllowedDomainsUpdated => "project-skew-protection-allowed-domains-updated",
                UserEventType.ProjectSkewProtectionMaxAgeUpdated => "project-skew-protection-max-age-updated",
                UserEventType.ProjectSkewProtectionThresholdUpdated => "project-skew-protection-threshold-updated",
                UserEventType.ProjectSourceFilesOutsideRootDirectoryUpdated => "project-source-files-outside-root-directory-updated",
                UserEventType.ProjectSpeedInsightsDisabled => "project-speed-insights-disabled",
                UserEventType.ProjectSpeedInsightsEnabled => "project-speed-insights-enabled",
                UserEventType.ProjectSpeedInsightsFreeDataStarted => "project-speed-insights-free-data-started",
                UserEventType.ProjectSsoProtection => "project-sso-protection",
                UserEventType.ProjectStaticIpsUpdated => "project-static-ips-updated",
                UserEventType.ProjectTransferRequestAccepted => "project-transfer-request-accepted",
                UserEventType.ProjectTransferRequestCanceled => "project-transfer-request-canceled",
                UserEventType.ProjectTransferRequestCreated => "project-transfer-request-created",
                UserEventType.ProjectTransferRequestRejected => "project-transfer-request-rejected",
                UserEventType.ProjectTransferRequestRejectedByDestination => "project-transfer-request-rejected-by-destination",
                UserEventType.ProjectTrustedIps => "project-trusted-ips",
                UserEventType.ProjectTrustedSources => "project-trusted-sources",
                UserEventType.ProjectUnpaused => "project-unpaused",
                UserEventType.ProjectWebAnalyticsDisabled => "project-web-analytics-disabled",
                UserEventType.ProjectWebAnalyticsEnabled => "project-web-analytics-enabled",
                UserEventType.ProtectedGitScopeAdded => "protected-git-scope-added",
                UserEventType.ProtectedGitScopeRemoved => "protected-git-scope-removed",
                UserEventType.RepositoryCiEnvVariableCreate => "repository-ci-env-variable-create",
                UserEventType.RepositoryCiEnvVariableDelete => "repository-ci-env-variable-delete",
                UserEventType.RepositoryCiEnvVariableUpdate => "repository-ci-env-variable-update",
                UserEventType.RuntimeCachePurgeAll => "runtime-cache-purge-all",
                UserEventType.SamlConnectionCreated => "saml-connection-created",
                UserEventType.SamlConnectionDeleted => "saml-connection-deleted",
                UserEventType.SamlIdpMaterialDeleted => "saml-idp-material-deleted",
                UserEventType.SamlIdpMaterialPendingSet => "saml-idp-material-pending-set",
                UserEventType.SamlIdpMaterialSet => "saml-idp-material-set",
                UserEventType.SamlIdpMaterialSystemDeleted => "saml-idp-material-system-deleted",
                UserEventType.SamlIdpMaterialSystemSet => "saml-idp-material-system-set",
                UserEventType.SamlLoginProviderChanged => "saml-login-provider-changed",
                UserEventType.SandboxAiGatewayCredentialsConfigured => "sandbox-ai-gateway-credentials-configured",
                UserEventType.SandboxAliasAssigned => "sandbox-alias-assigned",
                UserEventType.SandboxAliasDelete => "sandbox-alias-delete",
                UserEventType.SandboxDriveCreated => "sandbox-drive-created",
                UserEventType.SandboxDriveDeleted => "sandbox-drive-deleted",
                UserEventType.SandboxDriveSnapshotCreated => "sandbox-drive-snapshot-created",
                UserEventType.SandboxDriveSnapshotDeleted => "sandbox-drive-snapshot-deleted",
                UserEventType.SandboxExpiryNotificationLeadTimeUpdated => "sandbox-expiry-notification-lead-time-updated",
                UserEventType.SandboxNpmCredentialsConfigured => "sandbox-npm-credentials-configured",
                UserEventType.SandboxProcessesUpdated => "sandbox-processes-updated",
                UserEventType.SandboxSignedCommitIdentityConfigured => "sandbox-signed-commit-identity-configured",
                UserEventType.SandboxSnapshotRegionsUpdated => "sandbox-snapshot-regions-updated",
                UserEventType.Scale => "scale",
                UserEventType.ScaleAuto => "scale-auto",
                UserEventType.ScheduleCreated => "schedule-created",
                UserEventType.ScheduleDeleted => "schedule-deleted",
                UserEventType.ScheduleDisabled => "schedule-disabled",
                UserEventType.ScheduleEnabled => "schedule-enabled",
                UserEventType.ScheduleInvoked => "schedule-invoked",
                UserEventType.SchedulePayloadRead => "schedule-payload-read",
                UserEventType.ScheduleUpdated => "schedule-updated",
                UserEventType.SecondaryEmailAdded => "secondary-email-added",
                UserEventType.SecondaryEmailRemoved => "secondary-email-removed",
                UserEventType.SecondaryEmailVerified => "secondary-email-verified",
                UserEventType.SecretAdd => "secret-add",
                UserEventType.SecretDelete => "secret-delete",
                UserEventType.SecretRename => "secret-rename",
                UserEventType.SecurityListCreated => "security-list-created",
                UserEventType.SecurityListDeleted => "security-list-deleted",
                UserEventType.SecurityListUpdated => "security-list-updated",
                UserEventType.SecurityPlusUpdated => "security-plus-updated",
                UserEventType.SetBio => "set-bio",
                UserEventType.SetName => "set-name",
                UserEventType.SetProfiles => "set-profiles",
                UserEventType.SetScale => "set-scale",
                UserEventType.SharedEnvVariableCreate => "shared-env-variable-create",
                UserEventType.SharedEnvVariableDelete => "shared-env-variable-delete",
                UserEventType.SharedEnvVariableRead => "shared-env-variable-read",
                UserEventType.SharedEnvVariableRepoLink => "shared-env-variable-repo-link",
                UserEventType.SharedEnvVariableRepoUnlink => "shared-env-variable-repo-unlink",
                UserEventType.SharedEnvVariableUpdate => "shared-env-variable-update",
                UserEventType.ShowIpAddresses => "show-ip-addresses",
                UserEventType.Signup => "signup",
                UserEventType.SignupViaBitbucket => "signup-via-bitbucket",
                UserEventType.SignupViaGithub => "signup-via-github",
                UserEventType.SignupViaGitlab => "signup-via-gitlab",
                UserEventType.SpeedInsightsSettingsUpdated => "speed-insights-settings-updated",
                UserEventType.SpendCreated => "spend-created",
                UserEventType.SpendDeleted => "spend-deleted",
                UserEventType.SpendUpdated => "spend-updated",
                UserEventType.SsoLogin => "sso-login",
                UserEventType.StartupTermsAccepted => "startup-terms-accepted",
                UserEventType.StorageAcceptTos => "storage-accept-tos",
                UserEventType.StorageAccessTokenSet => "storage-access-token-set",
                UserEventType.StorageAccessedDataBrowser => "storage-accessed-data-browser",
                UserEventType.StorageConnectProject => "storage-connect-project",
                UserEventType.StorageCreate => "storage-create",
                UserEventType.StorageDelete => "storage-delete",
                UserEventType.StorageDisconnectProject => "storage-disconnect-project",
                UserEventType.StorageDisconnectProjects => "storage-disconnect-projects",
                UserEventType.StorageInactiveStoreDeleted => "storage-inactive-store-deleted",
                UserEventType.StorageResetCredentials => "storage-reset-credentials",
                UserEventType.StorageResourceReplCommand => "storage-resource-repl-command",
                UserEventType.StorageSetLocked => "storage-set-locked",
                UserEventType.StorageTransferInSuccess => "storage-transfer-in-success",
                UserEventType.StorageTransferOutSuccess => "storage-transfer-out-success",
                UserEventType.StorageTransferRequestCreated => "storage-transfer-request-created",
                UserEventType.StorageUpdate => "storage-update",
                UserEventType.StorageUpdateProjectConnection => "storage-update-project-connection",
                UserEventType.StorageUpgradeProjectConnectionToOidc => "storage-upgrade-project-connection-to-oidc",
                UserEventType.StorageViewSecret => "storage-view-secret",
                UserEventType.StrictConnectors => "strict-connectors",
                UserEventType.StrictDeploymentProtectionSettings => "strict-deployment-protection-settings",
                UserEventType.StrictPasswordProtectionSettings => "strict-password-protection-settings",
                UserEventType.StrictShareableLinks => "strict-shareable-links",
                UserEventType.SubscriptionCreated => "subscription-created",
                UserEventType.SubscriptionProductAdded => "subscription-product-added",
                UserEventType.SubscriptionProductRemoved => "subscription-product-removed",
                UserEventType.SubscriptionUpdated => "subscription-updated",
                UserEventType.SupportSessionCreated => "support-session-created",
                UserEventType.Team => "team",
                UserEventType.TeamAgentBillingMigrationDecisionChanged => "team-agent-billing-migration-decision-changed",
                UserEventType.TeamAvatarUpdate => "team-avatar-update",
                UserEventType.TeamCollaborationSettingsUpdated => "team-collaboration-settings-updated",
                UserEventType.TeamDataCacheUserDisabledUpdated => "team-data-cache-user-disabled-updated",
                UserEventType.TeamDefaultBuildMachineUpdated => "team-default-build-machine-updated",
                UserEventType.TeamDefaultPassportUpdated => "team-default-passport-updated",
                UserEventType.TeamDelete => "team-delete",
                UserEventType.TeamDeploymentPolicyUpdated => "team-deployment-policy-updated",
                UserEventType.TeamDeploymentStorageHighRetentionOptIn => "team-deployment-storage-high-retention-opt-in",
                UserEventType.TeamDeploymentStorageRetentionOptOut => "team-deployment-storage-retention-opt-out",
                UserEventType.TeamDomainVerificationCreated => "team-domain-verification-created",
                UserEventType.TeamDomainVerificationDeleted => "team-domain-verification-deleted",
                UserEventType.TeamDomainVerificationVerified => "team-domain-verification-verified",
                UserEventType.TeamEmailDomainUpdate => "team-email-domain-update",
                UserEventType.TeamEmuUpdated => "team-emu-updated",
                UserEventType.TeamEndedTrial => "team-ended-trial",
                UserEventType.TeamFirewallConfigModified => "team-firewall-config-modified",
                UserEventType.TeamFirewallConfigPromoted => "team-firewall-config-promoted",
                UserEventType.TeamGitRepositoryDispatchEventsToggled => "team-git-repository-dispatch-events-toggled",
                UserEventType.TeamGitRequireVerifiedCommitsToggled => "team-git-require-verified-commits-toggled",
                UserEventType.TeamInviteBulkDelete => "team-invite-bulk-delete",
                UserEventType.TeamInviteCodeReset => "team-invite-code-reset",
                UserEventType.TeamInviteLinkCreated => "team-invite-link-created",
                UserEventType.TeamInviteLinkDeleted => "team-invite-link-deleted",
                UserEventType.TeamIpBlockingRulesCreated => "team-ip-blocking-rules-created",
                UserEventType.TeamIpBlockingRulesRemoved => "team-ip-blocking-rules-removed",
                UserEventType.TeamMemberAdd => "team-member-add",
                UserEventType.TeamMemberConfirmRequest => "team-member-confirm-request",
                UserEventType.TeamMemberDeclineRequest => "team-member-decline-request",
                UserEventType.TeamMemberDelete => "team-member-delete",
                UserEventType.TeamMemberEntitlementAdded => "team-member-entitlement-added",
                UserEventType.TeamMemberEntitlementCanceled => "team-member-entitlement-canceled",
                UserEventType.TeamMemberEntitlementReactivated => "team-member-entitlement-reactivated",
                UserEventType.TeamMemberEntitlementRemoved => "team-member-entitlement-removed",
                UserEventType.TeamMemberJoin => "team-member-join",
                UserEventType.TeamMemberLeave => "team-member-leave",
                UserEventType.TeamMemberRequestAccess => "team-member-request-access",
                UserEventType.TeamMemberRoleUpdate => "team-member-role-update",
                UserEventType.TeamMemberSsoAuthorizationAttempt => "team-member-sso-authorization-attempt",
                UserEventType.TeamMfaEnforcementUpdated => "team-mfa-enforcement-updated",
                UserEventType.TeamNameUpdate => "team-name-update",
                UserEventType.TeamPaidInvoice => "team-paid-invoice",
                UserEventType.TeamProgramEnrollmentChanged => "team-program-enrollment-changed",
                UserEventType.TeamRemoteCachingPurge => "team-remote-caching-purge",
                UserEventType.TeamRemoteCachingUpdate => "team-remote-caching-update",
                UserEventType.TeamRuntimeCacheUpdated => "team-runtime-cache-updated",
                UserEventType.TeamSamlEnforced => "team-saml-enforced",
                UserEventType.TeamSamlRoles => "team-saml-roles",
                UserEventType.TeamSlugUpdate => "team-slug-update",
                UserEventType.TeamTokensInvalidated => "team-tokens-invalidated",
                UserEventType.TracingConfigured => "tracing-configured",
                UserEventType.TracingDisabled => "tracing-disabled",
                UserEventType.TracingPaused => "tracing-paused",
                UserEventType.TracingResumed => "tracing-resumed",
                UserEventType.UnlinkLoginConnection => "unlink-login-connection",
                UserEventType.UpdateAccountFlowDismissed => "update-account-flow-dismissed",
                UserEventType.UpdateAccountFlowTriggered => "update-account-flow-triggered",
                UserEventType.UserAutoBlockConfigured => "user-auto-block-configured",
                UserEventType.UserBlocked => "user-blocked",
                UserEventType.UserDelete => "user-delete",
                UserEventType.UserDeleteRequested => "user-delete-requested",
                UserEventType.UserEmuAccountArchived => "user-emu-account-archived",
                UserEventType.UserEmuAccountDeleted => "user-emu-account-deleted",
                UserEventType.UserEmuAccountRecovered => "user-emu-account-recovered",
                UserEventType.UserEmuAccountUpdateOptedIn => "user-emu-account-update-opted-in",
                UserEventType.UserEmuAccountUpdateOptedOut => "user-emu-account-update-opted-out",
                UserEventType.UserEmuRecoveryEmailSent => "user-emu-recovery-email-sent",
                UserEventType.UserEmuRecoveryInitiated => "user-emu-recovery-initiated",
                UserEventType.UserEmuToggled => "user-emu-toggled",
                UserEventType.UserLandingPageUpdated => "user-landing-page-updated",
                UserEventType.UserMfaChallengeFailed => "user-mfa-challenge-failed",
                UserEventType.UserMfaChallengeInitiated => "user-mfa-challenge-initiated",
                UserEventType.UserMfaChallengeVerified => "user-mfa-challenge-verified",
                UserEventType.UserMfaChangeFailed => "user-mfa-change-failed",
                UserEventType.UserMfaConfigurationUpdated => "user-mfa-configuration-updated",
                UserEventType.UserMfaRecoveryCodeUsed => "user-mfa-recovery-code-used",
                UserEventType.UserMfaRecoveryCodesRegenerated => "user-mfa-recovery-codes-regenerated",
                UserEventType.UserMfaRemoved => "user-mfa-removed",
                UserEventType.UserMfaSetupSkipped => "user-mfa-setup-skipped",
                UserEventType.UserMfaTotpVerificationStarted => "user-mfa-totp-verification-started",
                UserEventType.UserMfaTotpVerified => "user-mfa-totp-verified",
                UserEventType.UserPhoneRemoved => "user-phone-removed",
                UserEventType.UserPhoneUpdated => "user-phone-updated",
                UserEventType.UserPrimaryEmailUpdated => "user-primary-email-updated",
                UserEventType.UserProviderEmailClaimEvaluated => "user-provider-email-claim-evaluated",
                UserEventType.UserSudoModeRemoved => "user-sudo-mode-removed",
                UserEventType.UserTokenCreated => "user-token-created",
                UserEventType.UserTokenDeleted => "user-token-deleted",
                UserEventType.UserTokensDeleted => "user-tokens-deleted",
                UserEventType.UserUnblocked => "user-unblocked",
                UserEventType.Username => "username",
                UserEventType.V0ChatAiUsage => "v0-chat-ai-usage",
                UserEventType.V0ChatCreated => "v0-chat-created",
                UserEventType.V0ChatMessageSent => "v0-chat-message-sent",
                UserEventType.V0MigrationPaymentConfirmed => "v0-migration-payment-confirmed",
                UserEventType.V0MigrationSubscriptionCompleted => "v0-migration-subscription-completed",
                UserEventType.V0SharedPoolCreditLimitDefaultUpdated => "v0-shared-pool-credit-limit-default-updated",
                UserEventType.V0SharedPoolCreditLimitUpdated => "v0-shared-pool-credit-limit-updated",
                UserEventType.VcrImageDeleted => "vcr-image-deleted",
                UserEventType.VcrImagePulled => "vcr-image-pulled",
                UserEventType.VcrImagePushed => "vcr-image-pushed",
                UserEventType.VcrRepositoryCreated => "vcr-repository-created",
                UserEventType.VcrRepositoryDeleted => "vcr-repository-deleted",
                UserEventType.VcrRepositoryPermissionAdded => "vcr-repository-permission-added",
                UserEventType.VcrRepositoryPermissionRemoved => "vcr-repository-permission-removed",
                UserEventType.VcrRepositoryPermissionsCleared => "vcr-repository-permissions-cleared",
                UserEventType.VcrRepositoryVisibilityChanged => "vcr-repository-visibility-changed",
                UserEventType.VercelAgentElevatedPermissionsApproved => "vercel-agent-elevated-permissions-approved",
                UserEventType.VercelAgentElevatedPermissionsClosed => "vercel-agent-elevated-permissions-closed",
                UserEventType.VercelAgentElevatedPermissionsDenied => "vercel-agent-elevated-permissions-denied",
                UserEventType.VercelAgentElevatedPermissionsRequested => "vercel-agent-elevated-permissions-requested",
                UserEventType.VercelAgentSecurityFindingClosed => "vercel-agent-security-finding-closed",
                UserEventType.VercelAgentSecurityFindingCreated => "vercel-agent-security-finding-created",
                UserEventType.VercelAgentSecurityFindingDismissed => "vercel-agent-security-finding-dismissed",
                UserEventType.VercelAgentSecurityFindingFixApplied => "vercel-agent-security-finding-fix-applied",
                UserEventType.VercelAgentSecurityFindingReopened => "vercel-agent-security-finding-reopened",
                UserEventType.VercelAgentSecurityFindingResolved => "vercel-agent-security-finding-resolved",
                UserEventType.VercelAgentSecurityReviewPolicyDeleted => "vercel-agent-security-review-policy-deleted",
                UserEventType.VercelAgentSecurityReviewPolicyUpdated => "vercel-agent-security-review-policy-updated",
                UserEventType.VercelAgentSessionCreated => "vercel-agent-session-created",
                UserEventType.VercelAgentTeamTrialCreditsApplied => "vercel-agent-team-trial-credits-applied",
                UserEventType.VercelAppInstallationRequestDismissed => "vercel-app-installation-request-dismissed",
                UserEventType.VercelAppInstallationRequested => "vercel-app-installation-requested",
                UserEventType.VercelAppInstallationUpdated => "vercel-app-installation-updated",
                UserEventType.VercelAppInstalled => "vercel-app-installed",
                UserEventType.VercelAppTokensRevoked => "vercel-app-tokens-revoked",
                UserEventType.VercelAppUninstalled => "vercel-app-uninstalled",
                UserEventType.VercelCiRepositoryGithubRunnersUpdated => "vercel-ci-repository-github-runners-updated",
                UserEventType.VercelCiRepositorySettingsUpdated => "vercel-ci-repository-settings-updated",
                UserEventType.VercelCiRunApproved => "vercel-ci-run-approved",
                UserEventType.VercelCiRunCanceled => "vercel-ci-run-canceled",
                UserEventType.VercelCiTaskAnalysisCreated => "vercel-ci-task-analysis-created",
                UserEventType.VercelPostgresConnectionLimitChanged => "vercel-postgres-connection-limit-changed",
                UserEventType.VercelPostgresDatabaseCreated => "vercel-postgres-database-created",
                UserEventType.VercelPostgresDatabaseDeleted => "vercel-postgres-database-deleted",
                UserEventType.VercelPostgresDatabaseTokenCreated => "vercel-postgres-database-token-created",
                UserEventType.VercelPostgresPoolTierChanged => "vercel-postgres-pool-tier-changed",
                UserEventType.VercelPostgresSqlQueryExecuted => "vercel-postgres-sql-query-executed",
                UserEventType.VercelToolbar => "vercel-toolbar",
                UserEventType.VpcPeeringConnectionAccepted => "vpc-peering-connection-accepted",
                UserEventType.VpcPeeringConnectionDeleted => "vpc-peering-connection-deleted",
                UserEventType.VpcPeeringConnectionRejected => "vpc-peering-connection-rejected",
                UserEventType.VpcPeeringConnectionUpdated => "vpc-peering-connection-updated",
                UserEventType.VulnerabilityBannerDismissed => "vulnerability-banner-dismissed",
                UserEventType.WebAnalyticsSummarySubscriptionUpdated => "web-analytics-summary-subscription-updated",
                UserEventType.WebAnalyticsTierUpdated => "web-analytics-tier-updated",
                UserEventType.WebhookCreated => "webhook-created",
                UserEventType.WebhookDeleted => "webhook-deleted",
                UserEventType.WebhookUpdated => "webhook-updated",
                UserEventType.WorkflowDeploymentKeyAccessed => "workflow-deployment-key-accessed",
                UserEventType.WorkflowRunReenqueued => "workflow-run-reenqueued",
                UserEventType.XaaUpdated => "xaa-updated",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static UserEventType? ToEnum(string value)
        {
            return value switch
            {
                "access-group-created" => UserEventType.AccessGroupCreated,
                "access-group-deleted" => UserEventType.AccessGroupDeleted,
                "access-group-project-updated" => UserEventType.AccessGroupProjectUpdated,
                "access-group-updated" => UserEventType.AccessGroupUpdated,
                "access-group-user-added" => UserEventType.AccessGroupUserAdded,
                "access-group-user-removed" => UserEventType.AccessGroupUserRemoved,
                "admin-agentic-provisioning-account-unlinked" => UserEventType.AdminAgenticProvisioningAccountUnlinked,
                "admin-observability-disabled" => UserEventType.AdminObservabilityDisabled,
                "admin-plan-updated" => UserEventType.AdminPlanUpdated,
                "admin-preview-deployment-suffix-clear" => UserEventType.AdminPreviewDeploymentSuffixClear,
                "admin-project-transfer-request-canceled" => UserEventType.AdminProjectTransferRequestCanceled,
                "admin-saml-idp-material-deleted" => UserEventType.AdminSamlIdpMaterialDeleted,
                "admin-saml-idp-material-set" => UserEventType.AdminSamlIdpMaterialSet,
                "admin-saml-login-provider-changed" => UserEventType.AdminSamlLoginProviderChanged,
                "admin-saml-sp-signing-key-created" => UserEventType.AdminSamlSpSigningKeyCreated,
                "admin-saml-sp-signing-key-updated" => UserEventType.AdminSamlSpSigningKeyUpdated,
                "admin-secondary-email-added" => UserEventType.AdminSecondaryEmailAdded,
                "admin-secondary-email-removed" => UserEventType.AdminSecondaryEmailRemoved,
                "admin-team-name-update" => UserEventType.AdminTeamNameUpdate,
                "admin-team-slug-update" => UserEventType.AdminTeamSlugUpdate,
                "admin-user-delete" => UserEventType.AdminUserDelete,
                "admin-user-primary-email-updated" => UserEventType.AdminUserPrimaryEmailUpdated,
                "admin-username-updated" => UserEventType.AdminUsernameUpdated,
                "agentic-provisioning-account-blocked" => UserEventType.AgenticProvisioningAccountBlocked,
                "agentic-provisioning-account-linked" => UserEventType.AgenticProvisioningAccountLinked,
                "agentic-provisioning-account-relinked" => UserEventType.AgenticProvisioningAccountRelinked,
                "agentic-provisioning-account-unlinked" => UserEventType.AgenticProvisioningAccountUnlinked,
                "agentic-provisioning-credentials-rotated" => UserEventType.AgenticProvisioningCredentialsRotated,
                "agentic-provisioning-plan-changed" => UserEventType.AgenticProvisioningPlanChanged,
                "agentic-provisioning-team-created" => UserEventType.AgenticProvisioningTeamCreated,
                "ai-agent-usage-billing" => UserEventType.AiAgentUsageBilling,
                "ai-agent-usage-billing-consent" => UserEventType.AiAgentUsageBillingConsent,
                "ai-alert-investigation" => UserEventType.AiAlertInvestigation,
                "ai-code-review" => UserEventType.AiCodeReview,
                "ai-code-review-scope" => UserEventType.AiCodeReviewScope,
                "ai-gateway-access-policy-created" => UserEventType.AiGatewayAccessPolicyCreated,
                "ai-gateway-access-policy-deleted" => UserEventType.AiGatewayAccessPolicyDeleted,
                "ai-gateway-access-policy-member-added" => UserEventType.AiGatewayAccessPolicyMemberAdded,
                "ai-gateway-access-policy-member-removed" => UserEventType.AiGatewayAccessPolicyMemberRemoved,
                "ai-gateway-access-policy-updated" => UserEventType.AiGatewayAccessPolicyUpdated,
                "ai-gateway-ai-tracing-retention-updated" => UserEventType.AiGatewayAiTracingRetentionUpdated,
                "ai-gateway-api-key-created" => UserEventType.AiGatewayApiKeyCreated,
                "ai-gateway-api-key-deleted" => UserEventType.AiGatewayApiKeyDeleted,
                "ai-gateway-api-key-quota-updated" => UserEventType.AiGatewayApiKeyQuotaUpdated,
                "ai-gateway-auto-reload-updated" => UserEventType.AiGatewayAutoReloadUpdated,
                "ai-gateway-auto-router-created" => UserEventType.AiGatewayAutoRouterCreated,
                "ai-gateway-auto-router-deleted" => UserEventType.AiGatewayAutoRouterDeleted,
                "ai-gateway-auto-router-updated" => UserEventType.AiGatewayAutoRouterUpdated,
                "ai-gateway-budget-default-updated" => UserEventType.AiGatewayBudgetDefaultUpdated,
                "ai-gateway-byok-credential-created" => UserEventType.AiGatewayByokCredentialCreated,
                "ai-gateway-byok-credential-deleted" => UserEventType.AiGatewayByokCredentialDeleted,
                "ai-gateway-byok-credential-updated" => UserEventType.AiGatewayByokCredentialUpdated,
                "ai-gateway-byok-model-mappings-updated" => UserEventType.AiGatewayByokModelMappingsUpdated,
                "ai-gateway-credits-purchased" => UserEventType.AiGatewayCreditsPurchased,
                "ai-gateway-guardrails-updated" => UserEventType.AiGatewayGuardrailsUpdated,
                "ai-gateway-headquarters-updated" => UserEventType.AiGatewayHeadquartersUpdated,
                "ai-gateway-hipaa-compliance-toggled" => UserEventType.AiGatewayHipaaComplianceToggled,
                "ai-gateway-inference-hooks-consent-given" => UserEventType.AiGatewayInferenceHooksConsentGiven,
                "ai-gateway-inference-hooks-endpoint-updated" => UserEventType.AiGatewayInferenceHooksEndpointUpdated,
                "ai-gateway-inference-hooks-headers-cleared" => UserEventType.AiGatewayInferenceHooksHeadersCleared,
                "ai-gateway-inference-hooks-headers-updated" => UserEventType.AiGatewayInferenceHooksHeadersUpdated,
                "ai-gateway-inference-hooks-option-changed" => UserEventType.AiGatewayInferenceHooksOptionChanged,
                "ai-gateway-inference-hooks-previous-signing-secret-retired" => UserEventType.AiGatewayInferenceHooksPreviousSigningSecretRetired,
                "ai-gateway-inference-hooks-removed" => UserEventType.AiGatewayInferenceHooksRemoved,
                "ai-gateway-inference-hooks-settings-updated" => UserEventType.AiGatewayInferenceHooksSettingsUpdated,
                "ai-gateway-inference-hooks-signing-secret-created" => UserEventType.AiGatewayInferenceHooksSigningSecretCreated,
                "ai-gateway-inference-hooks-signing-secret-rotated" => UserEventType.AiGatewayInferenceHooksSigningSecretRotated,
                "ai-gateway-inference-hooks-toggled" => UserEventType.AiGatewayInferenceHooksToggled,
                "ai-gateway-inference-regions-updated" => UserEventType.AiGatewayInferenceRegionsUpdated,
                "ai-gateway-member-budget-changes" => UserEventType.AiGatewayMemberBudgetChanges,
                "ai-gateway-model-allowlist-models-updated" => UserEventType.AiGatewayModelAllowlistModelsUpdated,
                "ai-gateway-model-allowlist-toggled" => UserEventType.AiGatewayModelAllowlistToggled,
                "ai-gateway-model-catalog-alert-settings-updated" => UserEventType.AiGatewayModelCatalogAlertSettingsUpdated,
                "ai-gateway-policy-override-updated" => UserEventType.AiGatewayPolicyOverrideUpdated,
                "ai-gateway-private-model-created" => UserEventType.AiGatewayPrivateModelCreated,
                "ai-gateway-private-model-deleted" => UserEventType.AiGatewayPrivateModelDeleted,
                "ai-gateway-private-model-updated" => UserEventType.AiGatewayPrivateModelUpdated,
                "ai-gateway-private-provider-created" => UserEventType.AiGatewayPrivateProviderCreated,
                "ai-gateway-private-provider-deleted" => UserEventType.AiGatewayPrivateProviderDeleted,
                "ai-gateway-private-provider-updated" => UserEventType.AiGatewayPrivateProviderUpdated,
                "ai-gateway-prompt-training-opt-out-toggled" => UserEventType.AiGatewayPromptTrainingOptOutToggled,
                "ai-gateway-provider-allowlist-providers-updated" => UserEventType.AiGatewayProviderAllowlistProvidersUpdated,
                "ai-gateway-provider-allowlist-toggled" => UserEventType.AiGatewayProviderAllowlistToggled,
                "ai-gateway-router-archived" => UserEventType.AiGatewayRouterArchived,
                "ai-gateway-router-created" => UserEventType.AiGatewayRouterCreated,
                "ai-gateway-router-deleted" => UserEventType.AiGatewayRouterDeleted,
                "ai-gateway-router-restored" => UserEventType.AiGatewayRouterRestored,
                "ai-gateway-router-updated" => UserEventType.AiGatewayRouterUpdated,
                "ai-gateway-rule-created" => UserEventType.AiGatewayRuleCreated,
                "ai-gateway-rule-deleted" => UserEventType.AiGatewayRuleDeleted,
                "ai-gateway-rule-updated" => UserEventType.AiGatewayRuleUpdated,
                "ai-gateway-scope-budget-updated" => UserEventType.AiGatewayScopeBudgetUpdated,
                "ai-gateway-system-credential-fallback-opt-out-toggled" => UserEventType.AiGatewaySystemCredentialFallbackOptOutToggled,
                "ai-gateway-transcripts-default-disabled" => UserEventType.AiGatewayTranscriptsDefaultDisabled,
                "ai-gateway-transcripts-default-enabled" => UserEventType.AiGatewayTranscriptsDefaultEnabled,
                "ai-gateway-transcripts-disabled" => UserEventType.AiGatewayTranscriptsDisabled,
                "ai-gateway-transcripts-enabled" => UserEventType.AiGatewayTranscriptsEnabled,
                "ai-gateway-transcripts-retention-updated" => UserEventType.AiGatewayTranscriptsRetentionUpdated,
                "ai-gateway-virtual-model-config-archived" => UserEventType.AiGatewayVirtualModelConfigArchived,
                "ai-gateway-virtual-model-config-created" => UserEventType.AiGatewayVirtualModelConfigCreated,
                "ai-gateway-virtual-model-config-deleted" => UserEventType.AiGatewayVirtualModelConfigDeleted,
                "ai-gateway-virtual-model-config-restored" => UserEventType.AiGatewayVirtualModelConfigRestored,
                "ai-gateway-virtual-model-config-updated" => UserEventType.AiGatewayVirtualModelConfigUpdated,
                "ai-gateway-zero-data-retention-toggled" => UserEventType.AiGatewayZeroDataRetentionToggled,
                "ai-omniagent" => UserEventType.AiOmniagent,
                "ai-security-review" => UserEventType.AiSecurityReview,
                "ai-verification" => UserEventType.AiVerification,
                "alert-group-acknowledged" => UserEventType.AlertGroupAcknowledged,
                "alert-group-detected" => UserEventType.AlertGroupDetected,
                "alert-group-investigation-completed" => UserEventType.AlertGroupInvestigationCompleted,
                "alert-group-investigation-requested" => UserEventType.AlertGroupInvestigationRequested,
                "alert-group-mute-updated" => UserEventType.AlertGroupMuteUpdated,
                "alert-group-muted" => UserEventType.AlertGroupMuted,
                "alert-group-published" => UserEventType.AlertGroupPublished,
                "alert-group-unacknowledged" => UserEventType.AlertGroupUnacknowledged,
                "alert-group-unmuted" => UserEventType.AlertGroupUnmuted,
                "alert-investigation-project-allowlist-updated" => UserEventType.AlertInvestigationProjectAllowlistUpdated,
                "alert-investigation-severity-scope-updated" => UserEventType.AlertInvestigationSeverityScopeUpdated,
                "alert-resolved" => UserEventType.AlertResolved,
                "alert-rule-created" => UserEventType.AlertRuleCreated,
                "alert-rule-deleted" => UserEventType.AlertRuleDeleted,
                "alert-rule-updated" => UserEventType.AlertRuleUpdated,
                "alias" => UserEventType.Alias,
                "alias-chown" => UserEventType.AliasChown,
                "alias-delete" => UserEventType.AliasDelete,
                "alias-invite-created" => UserEventType.AliasInviteCreated,
                "alias-invite-joined" => UserEventType.AliasInviteJoined,
                "alias-invite-revoked" => UserEventType.AliasInviteRevoked,
                "alias-protection-bypass-created" => UserEventType.AliasProtectionBypassCreated,
                "alias-protection-bypass-exception" => UserEventType.AliasProtectionBypassException,
                "alias-protection-bypass-read" => UserEventType.AliasProtectionBypassRead,
                "alias-protection-bypass-regenerated" => UserEventType.AliasProtectionBypassRegenerated,
                "alias-protection-bypass-revoked" => UserEventType.AliasProtectionBypassRevoked,
                "alias-system" => UserEventType.AliasSystem,
                "alias-user-scoped-access-denied" => UserEventType.AliasUserScopedAccessDenied,
                "alias-user-scoped-access-granted" => UserEventType.AliasUserScopedAccessGranted,
                "alias-user-scoped-access-requested" => UserEventType.AliasUserScopedAccessRequested,
                "alias-user-scoped-access-revoked" => UserEventType.AliasUserScopedAccessRevoked,
                "aliases-assigned" => UserEventType.AliasesAssigned,
                "api-key-updated" => UserEventType.ApiKeyUpdated,
                "attack-mode-disabled" => UserEventType.AttackModeDisabled,
                "attack-mode-enabled" => UserEventType.AttackModeEnabled,
                "audit-log-export-downloaded" => UserEventType.AuditLogExportDownloaded,
                "audit-log-export-requested" => UserEventType.AuditLogExportRequested,
                "authorization-session-created" => UserEventType.AuthorizationSessionCreated,
                "authorization-session-revoked" => UserEventType.AuthorizationSessionRevoked,
                "authorize-git-deployment" => UserEventType.AuthorizeGitDeployment,
                "auto-expose-system-envs" => UserEventType.AutoExposeSystemEnvs,
                "automation-approval-changed" => UserEventType.AutomationApprovalChanged,
                "avatar" => UserEventType.Avatar,
                "billing-settings-updated" => UserEventType.BillingSettingsUpdated,
                "bulk-redirects-settings-updated" => UserEventType.BulkRedirectsSettingsUpdated,
                "bulk-redirects-version-promoted" => UserEventType.BulkRedirectsVersionPromoted,
                "bulk-redirects-version-restored" => UserEventType.BulkRedirectsVersionRestored,
                "cert" => UserEventType.Cert,
                "cert-autorenew" => UserEventType.CertAutorenew,
                "cert-chown" => UserEventType.CertChown,
                "cert-clone" => UserEventType.CertClone,
                "cert-delete" => UserEventType.CertDelete,
                "cert-renew" => UserEventType.CertRenew,
                "cert-replace" => UserEventType.CertReplace,
                "cert-system-create" => UserEventType.CertSystemCreate,
                "code-owners-assume-owners" => UserEventType.CodeOwnersAssumeOwners,
                "code-owners-config-updated" => UserEventType.CodeOwnersConfigUpdated,
                "compliance-document-downloaded" => UserEventType.ComplianceDocumentDownloaded,
                "compliance-document-previewed" => UserEventType.ComplianceDocumentPreviewed,
                "compliance-documents-bulk-downloaded" => UserEventType.ComplianceDocumentsBulkDownloaded,
                "concurrent-builds-update" => UserEventType.ConcurrentBuildsUpdate,
                "connect-approve-connector-request" => UserEventType.ConnectApproveConnectorRequest,
                "connect-attach-project" => UserEventType.ConnectAttachProject,
                "connect-bitbucket" => UserEventType.ConnectBitbucket,
                "connect-bitbucket-app" => UserEventType.ConnectBitbucketApp,
                "connect-branding-updated" => UserEventType.ConnectBrandingUpdated,
                "connect-cancel-mcp-event-subscription" => UserEventType.ConnectCancelMcpEventSubscription,
                "connect-configuration-created" => UserEventType.ConnectConfigurationCreated,
                "connect-configuration-deleted" => UserEventType.ConnectConfigurationDeleted,
                "connect-configuration-link-updated" => UserEventType.ConnectConfigurationLinkUpdated,
                "connect-configuration-linked" => UserEventType.ConnectConfigurationLinked,
                "connect-configuration-unlinked" => UserEventType.ConnectConfigurationUnlinked,
                "connect-configuration-updated" => UserEventType.ConnectConfigurationUpdated,
                "connect-create-connector" => UserEventType.ConnectCreateConnector,
                "connect-create-mcp-event-subscription" => UserEventType.ConnectCreateMcpEventSubscription,
                "connect-delete-connector" => UserEventType.ConnectDeleteConnector,
                "connect-delete-connector-request" => UserEventType.ConnectDeleteConnectorRequest,
                "connect-delete-installation" => UserEventType.ConnectDeleteInstallation,
                "connect-detach-project" => UserEventType.ConnectDetachProject,
                "connect-github" => UserEventType.ConnectGithub,
                "connect-github-custom-host" => UserEventType.ConnectGithubCustomHost,
                "connect-github-limited" => UserEventType.ConnectGithubLimited,
                "connect-gitlab" => UserEventType.ConnectGitlab,
                "connect-gitlab-app" => UserEventType.ConnectGitlabApp,
                "connect-import-tokens" => UserEventType.ConnectImportTokens,
                "connect-provision-connector-request" => UserEventType.ConnectProvisionConnectorRequest,
                "connect-reject-connector-request" => UserEventType.ConnectRejectConnectorRequest,
                "connect-revoke-all-tokens" => UserEventType.ConnectRevokeAllTokens,
                "connect-submit-connector-request" => UserEventType.ConnectSubmitConnectorRequest,
                "connect-update-connector" => UserEventType.ConnectUpdateConnector,
                "connect-update-connector-request" => UserEventType.ConnectUpdateConnectorRequest,
                "connect-update-trigger-destinations" => UserEventType.ConnectUpdateTriggerDestinations,
                "connect-upsert-installation" => UserEventType.ConnectUpsertInstallation,
                "connect-withdraw-connector-request" => UserEventType.ConnectWithdrawConnectorRequest,
                "custom-alert-created" => UserEventType.CustomAlertCreated,
                "custom-alert-deleted" => UserEventType.CustomAlertDeleted,
                "custom-alert-updated" => UserEventType.CustomAlertUpdated,
                "custom-environments-settings-updated" => UserEventType.CustomEnvironmentsSettingsUpdated,
                "custom-metric-metadata-deleted" => UserEventType.CustomMetricMetadataDeleted,
                "custom-metric-metadata-updated" => UserEventType.CustomMetricMetadataUpdated,
                "custom-suffix-clear" => UserEventType.CustomSuffixClear,
                "custom-suffix-disable" => UserEventType.CustomSuffixDisable,
                "custom-suffix-enable" => UserEventType.CustomSuffixEnable,
                "custom-suffix-pending" => UserEventType.CustomSuffixPending,
                "custom-suffix-ready" => UserEventType.CustomSuffixReady,
                "default-password-protection" => UserEventType.DefaultPasswordProtection,
                "default-sso-protection" => UserEventType.DefaultSsoProtection,
                "deploy-hook-created" => UserEventType.DeployHookCreated,
                "deploy-hook-deduped" => UserEventType.DeployHookDeduped,
                "deploy-hook-deleted" => UserEventType.DeployHookDeleted,
                "deploy-hook-processed" => UserEventType.DeployHookProcessed,
                "deployment" => UserEventType.Deployment,
                "deployment-check-created" => UserEventType.DeploymentCheckCreated,
                "deployment-check-deleted" => UserEventType.DeploymentCheckDeleted,
                "deployment-check-updated" => UserEventType.DeploymentCheckUpdated,
                "deployment-chown" => UserEventType.DeploymentChown,
                "deployment-creation-blocked" => UserEventType.DeploymentCreationBlocked,
                "deployment-delete" => UserEventType.DeploymentDelete,
                "deployment-policy-blocked" => UserEventType.DeploymentPolicyBlocked,
                "deployment-protection-access-requests" => UserEventType.DeploymentProtectionAccessRequests,
                "deployment-undeleted" => UserEventType.DeploymentUndeleted,
                "disabled-integration-installation-removed" => UserEventType.DisabledIntegrationInstallationRemoved,
                "disconnect-bitbucket-app" => UserEventType.DisconnectBitbucketApp,
                "disconnect-entire" => UserEventType.DisconnectEntire,
                "disconnect-entire-installation" => UserEventType.DisconnectEntireInstallation,
                "disconnect-github" => UserEventType.DisconnectGithub,
                "disconnect-github-custom-host" => UserEventType.DisconnectGithubCustomHost,
                "disconnect-github-limited" => UserEventType.DisconnectGithubLimited,
                "disconnect-gitlab-app" => UserEventType.DisconnectGitlabApp,
                "dns-add" => UserEventType.DnsAdd,
                "dns-delete" => UserEventType.DnsDelete,
                "dns-record-internal" => UserEventType.DnsRecordInternal,
                "dns-update" => UserEventType.DnsUpdate,
                "dns-zonefile-import" => UserEventType.DnsZonefileImport,
                "domain" => UserEventType.Domain,
                "domain-buy" => UserEventType.DomainBuy,
                "domain-cdn" => UserEventType.DomainCdn,
                "domain-chown" => UserEventType.DomainChown,
                "domain-custom-ns-change" => UserEventType.DomainCustomNsChange,
                "domain-delegated" => UserEventType.DomainDelegated,
                "domain-delete" => UserEventType.DomainDelete,
                "domain-ech-change" => UserEventType.DomainEchChange,
                "domain-move-in" => UserEventType.DomainMoveIn,
                "domain-move-out" => UserEventType.DomainMoveOut,
                "domain-move-out-request-sent" => UserEventType.DomainMoveOutRequestSent,
                "domain-renew-change" => UserEventType.DomainRenewChange,
                "domain-service-type-updated" => UserEventType.DomainServiceTypeUpdated,
                "domain-transfer-in" => UserEventType.DomainTransferIn,
                "domain-transfer-in-canceled" => UserEventType.DomainTransferInCanceled,
                "domain-transfer-in-completed" => UserEventType.DomainTransferInCompleted,
                "domain-zone-change" => UserEventType.DomainZoneChange,
                "domain-zone-change-internal" => UserEventType.DomainZoneChangeInternal,
                "drain-created" => UserEventType.DrainCreated,
                "drain-deleted" => UserEventType.DrainDeleted,
                "drain-disabled" => UserEventType.DrainDisabled,
                "drain-enabled" => UserEventType.DrainEnabled,
                "drain-updated" => UserEventType.DrainUpdated,
                "drive-created" => UserEventType.DriveCreated,
                "drive-deleted" => UserEventType.DriveDeleted,
                "drive-snapshot-created" => UserEventType.DriveSnapshotCreated,
                "drive-snapshot-deleted" => UserEventType.DriveSnapshotDeleted,
                "edge-cache-dangerously-delete-by-src-images" => UserEventType.EdgeCacheDangerouslyDeleteBySrcImages,
                "edge-cache-dangerously-delete-by-tags" => UserEventType.EdgeCacheDangerouslyDeleteByTags,
                "edge-cache-dangerously-delete-immutable-static" => UserEventType.EdgeCacheDangerouslyDeleteImmutableStatic,
                "edge-cache-invalidate-by-src-images" => UserEventType.EdgeCacheInvalidateBySrcImages,
                "edge-cache-invalidate-by-tags" => UserEventType.EdgeCacheInvalidateByTags,
                "edge-cache-purge-all" => UserEventType.EdgeCachePurgeAll,
                "edge-cache-rollback-purge" => UserEventType.EdgeCacheRollbackPurge,
                "edge-config-backup-restored" => UserEventType.EdgeConfigBackupRestored,
                "edge-config-created" => UserEventType.EdgeConfigCreated,
                "edge-config-deleted" => UserEventType.EdgeConfigDeleted,
                "edge-config-items-updated" => UserEventType.EdgeConfigItemsUpdated,
                "edge-config-schema-deleted" => UserEventType.EdgeConfigSchemaDeleted,
                "edge-config-schema-updated" => UserEventType.EdgeConfigSchemaUpdated,
                "edge-config-token-created" => UserEventType.EdgeConfigTokenCreated,
                "edge-config-token-deleted" => UserEventType.EdgeConfigTokenDeleted,
                "edge-config-transfer-in" => UserEventType.EdgeConfigTransferIn,
                "edge-config-transfer-out" => UserEventType.EdgeConfigTransferOut,
                "edge-config-updated" => UserEventType.EdgeConfigUpdated,
                "email" => UserEventType.Email,
                "email-notification-rule-removed" => UserEventType.EmailNotificationRuleRemoved,
                "email-notification-rule-updated" => UserEventType.EmailNotificationRuleUpdated,
                "emu-member-removed-unverified-domain" => UserEventType.EmuMemberRemovedUnverifiedDomain,
                "enforce-disjunctive-production-secrets" => UserEventType.EnforceDisjunctiveProductionSecrets,
                "enforce-sensitive-environment-variables" => UserEventType.EnforceSensitiveEnvironmentVariables,
                "env-variable-add" => UserEventType.EnvVariableAdd,
                "env-variable-delete" => UserEventType.EnvVariableDelete,
                "env-variable-edit" => UserEventType.EnvVariableEdit,
                "env-variable-masked" => UserEventType.EnvVariableMasked,
                "env-variable-read" => UserEventType.EnvVariableRead,
                "env-variable-read:cli:dev" => UserEventType.EnvVariableRead_cli_dev,
                "env-variable-read:cli:env:add" => UserEventType.EnvVariableRead_cli_env_add,
                "env-variable-read:cli:env:ls" => UserEventType.EnvVariableRead_cli_env_ls,
                "env-variable-read:cli:env:pull" => UserEventType.EnvVariableRead_cli_env_pull,
                "env-variable-read:cli:env:rm" => UserEventType.EnvVariableRead_cli_env_rm,
                "env-variable-read:cli:pull" => UserEventType.EnvVariableRead_cli_pull,
                "env-variable-read:unknown-source" => UserEventType.EnvVariableRead_unknownSource,
                "env-variable-read:v0:env:pull" => UserEventType.EnvVariableRead_v0_env_pull,
                "env-variable-rotated" => UserEventType.EnvVariableRotated,
                "experiment-created" => UserEventType.ExperimentCreated,
                "experiment-deleted" => UserEventType.ExperimentDeleted,
                "experiment-transitioned" => UserEventType.ExperimentTransitioned,
                "experiment-updated" => UserEventType.ExperimentUpdated,
                "firewall-bypass-created" => UserEventType.FirewallBypassCreated,
                "firewall-bypass-deleted" => UserEventType.FirewallBypassDeleted,
                "firewall-conditional-bypass-created" => UserEventType.FirewallConditionalBypassCreated,
                "firewall-conditional-bypass-deleted" => UserEventType.FirewallConditionalBypassDeleted,
                "firewall-conditional-bypass-updated" => UserEventType.FirewallConditionalBypassUpdated,
                "firewall-config-modified" => UserEventType.FirewallConfigModified,
                "firewall-config-promoted" => UserEventType.FirewallConfigPromoted,
                "firewall-config-removed" => UserEventType.FirewallConfigRemoved,
                "firewall-managed-rulegroup-updated" => UserEventType.FirewallManagedRulegroupUpdated,
                "firewall-managed-ruleset-updated" => UserEventType.FirewallManagedRulesetUpdated,
                "flag" => UserEventType.Flag,
                "flag-archived" => UserEventType.FlagArchived,
                "flag-created" => UserEventType.FlagCreated,
                "flag-deleted" => UserEventType.FlagDeleted,
                "flag-unarchived" => UserEventType.FlagUnarchived,
                "flag-updated" => UserEventType.FlagUpdated,
                "flags-connection-created" => UserEventType.FlagsConnectionCreated,
                "flags-connection-deleted" => UserEventType.FlagsConnectionDeleted,
                "flags-explorer-subscription" => UserEventType.FlagsExplorerSubscription,
                "flags-layer-created" => UserEventType.FlagsLayerCreated,
                "flags-layer-deleted" => UserEventType.FlagsLayerDeleted,
                "flags-layer-updated" => UserEventType.FlagsLayerUpdated,
                "flags-overrides-signed" => UserEventType.FlagsOverridesSigned,
                "flags-sdk-key" => UserEventType.FlagsSdkKey,
                "flags-sdk-key-added" => UserEventType.FlagsSdkKeyAdded,
                "flags-sdk-key-deleted" => UserEventType.FlagsSdkKeyDeleted,
                "flags-sdk-key-read" => UserEventType.FlagsSdkKeyRead,
                "flags-segment" => UserEventType.FlagsSegment,
                "flags-settings" => UserEventType.FlagsSettings,
                "flags-transferred" => UserEventType.FlagsTransferred,
                "flat-rate-cdn-auto-upgrade-consent" => UserEventType.FlatRateCdnAutoUpgradeConsent,
                "flat-rate-cdn-migration-opt-out" => UserEventType.FlatRateCdnMigrationOptOut,
                "git-integration-repo-push" => UserEventType.GitIntegrationRepoPush,
                "git-repository-claim-updated" => UserEventType.GitRepositoryClaimUpdated,
                "git_account_integration_link_added" => UserEventType.GitAccountIntegrationLinkAdded,
                "global-config-backup-restored" => UserEventType.GlobalConfigBackupRestored,
                "global-config-created" => UserEventType.GlobalConfigCreated,
                "global-config-deleted" => UserEventType.GlobalConfigDeleted,
                "global-config-items-updated" => UserEventType.GlobalConfigItemsUpdated,
                "global-config-schema-deleted" => UserEventType.GlobalConfigSchemaDeleted,
                "global-config-schema-updated" => UserEventType.GlobalConfigSchemaUpdated,
                "global-config-token-created" => UserEventType.GlobalConfigTokenCreated,
                "global-config-token-deleted" => UserEventType.GlobalConfigTokenDeleted,
                "global-config-transfer-in" => UserEventType.GlobalConfigTransferIn,
                "global-config-transfer-out" => UserEventType.GlobalConfigTransferOut,
                "global-config-updated" => UserEventType.GlobalConfigUpdated,
                "instant-rollback-created" => UserEventType.InstantRollbackCreated,
                "integration-access-token-settings-updated" => UserEventType.IntegrationAccessTokenSettingsUpdated,
                "integration-configuration-credential-revoked" => UserEventType.IntegrationConfigurationCredentialRevoked,
                "integration-configuration-credential-rotated" => UserEventType.IntegrationConfigurationCredentialRotated,
                "integration-configuration-owner-changed" => UserEventType.IntegrationConfigurationOwnerChanged,
                "integration-configuration-scope-change-confirmed" => UserEventType.IntegrationConfigurationScopeChangeConfirmed,
                "integration-configuration-transfer-in-success" => UserEventType.IntegrationConfigurationTransferInSuccess,
                "integration-configuration-transfer-out-success" => UserEventType.IntegrationConfigurationTransferOutSuccess,
                "integration-configurations-disabled" => UserEventType.IntegrationConfigurationsDisabled,
                "integration-installation-billing-plan-updated" => UserEventType.IntegrationInstallationBillingPlanUpdated,
                "integration-installation-completed" => UserEventType.IntegrationInstallationCompleted,
                "integration-installation-permission-updated" => UserEventType.IntegrationInstallationPermissionUpdated,
                "integration-installation-removed" => UserEventType.IntegrationInstallationRemoved,
                "integration-previous-secret-revoked" => UserEventType.IntegrationPreviousSecretRevoked,
                "integration-resource-redis-command-executed" => UserEventType.IntegrationResourceRedisCommandExecuted,
                "integration-resource-sql-query-executed" => UserEventType.IntegrationResourceSqlQueryExecuted,
                "integration-resource-token-minted" => UserEventType.IntegrationResourceTokenMinted,
                "integration-resource-token-rotation-policy-updated" => UserEventType.IntegrationResourceTokenRotationPolicyUpdated,
                "integration-resource-token-signing-key-activated" => UserEventType.IntegrationResourceTokenSigningKeyActivated,
                "integration-resource-token-signing-key-rotated" => UserEventType.IntegrationResourceTokenSigningKeyRotated,
                "integration-scope-changed" => UserEventType.IntegrationScopeChanged,
                "integration-secret-rotated" => UserEventType.IntegrationSecretRotated,
                "invoice-modified" => UserEventType.InvoiceModified,
                "invoice-refunded" => UserEventType.InvoiceRefunded,
                "invoice-reissued" => UserEventType.InvoiceReissued,
                "kms-issuer-created" => UserEventType.KmsIssuerCreated,
                "kms-issuer-deleted" => UserEventType.KmsIssuerDeleted,
                "kms-issuer-key-activated" => UserEventType.KmsIssuerKeyActivated,
                "kms-issuer-key-created" => UserEventType.KmsIssuerKeyCreated,
                "kms-issuer-key-revoked" => UserEventType.KmsIssuerKeyRevoked,
                "kms-issuer-key-rotated" => UserEventType.KmsIssuerKeyRotated,
                "kms-issuer-policy-created" => UserEventType.KmsIssuerPolicyCreated,
                "kms-issuer-policy-deleted" => UserEventType.KmsIssuerPolicyDeleted,
                "kms-issuer-policy-updated" => UserEventType.KmsIssuerPolicyUpdated,
                "kms-issuer-updated" => UserEventType.KmsIssuerUpdated,
                "log-drain-created" => UserEventType.LogDrainCreated,
                "log-drain-deleted" => UserEventType.LogDrainDeleted,
                "log-drain-disabled" => UserEventType.LogDrainDisabled,
                "log-drain-enabled" => UserEventType.LogDrainEnabled,
                "login" => UserEventType.Login,
                "login-connection-linked" => UserEventType.LoginConnectionLinked,
                "login-connection-unlinked" => UserEventType.LoginConnectionUnlinked,
                "managed-project-config-updated" => UserEventType.ManagedProjectConfigUpdated,
                "managed-project-request-token-created" => UserEventType.ManagedProjectRequestTokenCreated,
                "manual-deployment-promotion-created" => UserEventType.ManualDeploymentPromotionCreated,
                "marketplace-auto-card-collection-updated" => UserEventType.MarketplaceAutoCardCollectionUpdated,
                "marketplace-billing-collection-updated" => UserEventType.MarketplaceBillingCollectionUpdated,
                "marketplace-flex-commit-opt-in" => UserEventType.MarketplaceFlexCommitOptIn,
                "marketplace-integration-allowlist-updated" => UserEventType.MarketplaceIntegrationAllowlistUpdated,
                "messageboard-channel-created" => UserEventType.MessageboardChannelCreated,
                "messageboard-channel-updated" => UserEventType.MessageboardChannelUpdated,
                "messageboard-created" => UserEventType.MessageboardCreated,
                "messageboard-deleted" => UserEventType.MessageboardDeleted,
                "messageboard-grant-created" => UserEventType.MessageboardGrantCreated,
                "messageboard-grant-revoked" => UserEventType.MessageboardGrantRevoked,
                "messageboard-grant-updated" => UserEventType.MessageboardGrantUpdated,
                "messageboard-private-channel-created" => UserEventType.MessageboardPrivateChannelCreated,
                "messageboard-private-channel-updated" => UserEventType.MessageboardPrivateChannelUpdated,
                "messageboard-private-created" => UserEventType.MessageboardPrivateCreated,
                "messageboard-private-deleted" => UserEventType.MessageboardPrivateDeleted,
                "messageboard-private-grant-created" => UserEventType.MessageboardPrivateGrantCreated,
                "messageboard-private-grant-revoked" => UserEventType.MessageboardPrivateGrantRevoked,
                "messageboard-private-grant-updated" => UserEventType.MessageboardPrivateGrantUpdated,
                "messageboard-private-project-granted" => UserEventType.MessageboardPrivateProjectGranted,
                "messageboard-private-project-revoked" => UserEventType.MessageboardPrivateProjectRevoked,
                "messageboard-private-restored" => UserEventType.MessageboardPrivateRestored,
                "messageboard-private-sync-created" => UserEventType.MessageboardPrivateSyncCreated,
                "messageboard-private-sync-removed" => UserEventType.MessageboardPrivateSyncRemoved,
                "messageboard-private-updated" => UserEventType.MessageboardPrivateUpdated,
                "messageboard-project-channel-created" => UserEventType.MessageboardProjectChannelCreated,
                "messageboard-project-created" => UserEventType.MessageboardProjectCreated,
                "messageboard-project-granted" => UserEventType.MessageboardProjectGranted,
                "messageboard-project-private-channel-created" => UserEventType.MessageboardProjectPrivateChannelCreated,
                "messageboard-project-revoked" => UserEventType.MessageboardProjectRevoked,
                "messageboard-restored" => UserEventType.MessageboardRestored,
                "messageboard-schema-registered" => UserEventType.MessageboardSchemaRegistered,
                "messageboard-sync-created" => UserEventType.MessageboardSyncCreated,
                "messageboard-sync-removed" => UserEventType.MessageboardSyncRemoved,
                "messageboard-updated" => UserEventType.MessageboardUpdated,
                "messageboard-visibility-updated" => UserEventType.MessageboardVisibilityUpdated,
                "microfrontend-group-added" => UserEventType.MicrofrontendGroupAdded,
                "microfrontend-group-deleted" => UserEventType.MicrofrontendGroupDeleted,
                "microfrontend-group-updated" => UserEventType.MicrofrontendGroupUpdated,
                "microfrontend-project-added-to-group" => UserEventType.MicrofrontendProjectAddedToGroup,
                "microfrontend-project-removed-from-group" => UserEventType.MicrofrontendProjectRemovedFromGroup,
                "microfrontend-project-updated" => UserEventType.MicrofrontendProjectUpdated,
                "monitoring-alert-updated" => UserEventType.MonitoringAlertUpdated,
                "monitoring-disabled" => UserEventType.MonitoringDisabled,
                "monitoring-enabled" => UserEventType.MonitoringEnabled,
                "oauth-app-connection-created" => UserEventType.OauthAppConnectionCreated,
                "oauth-app-connection-removed" => UserEventType.OauthAppConnectionRemoved,
                "oauth-app-connection-updated" => UserEventType.OauthAppConnectionUpdated,
                "oauth-app-created" => UserEventType.OauthAppCreated,
                "oauth-app-deleted" => UserEventType.OauthAppDeleted,
                "oauth-app-secret-deleted" => UserEventType.OauthAppSecretDeleted,
                "oauth-app-secret-generated" => UserEventType.OauthAppSecretGenerated,
                "oauth-app-token-created" => UserEventType.OauthAppTokenCreated,
                "oauth-app-updated" => UserEventType.OauthAppUpdated,
                "observability-disabled" => UserEventType.ObservabilityDisabled,
                "observability-enabled" => UserEventType.ObservabilityEnabled,
                "observability-plus-project-disabled" => UserEventType.ObservabilityPlusProjectDisabled,
                "observability-plus-project-enabled" => UserEventType.ObservabilityPlusProjectEnabled,
                "oidc-policy-created" => UserEventType.OidcPolicyCreated,
                "oidc-policy-deleted" => UserEventType.OidcPolicyDeleted,
                "oidc-policy-updated" => UserEventType.OidcPolicyUpdated,
                "oidc-policy-used-to-obtain-app-token" => UserEventType.OidcPolicyUsedToObtainAppToken,
                "org-firewall-config-modified" => UserEventType.OrgFirewallConfigModified,
                "org-firewall-config-promoted" => UserEventType.OrgFirewallConfigPromoted,
                "organization-admin-grant" => UserEventType.OrganizationAdminGrant,
                "organization-admin-invite-revoked" => UserEventType.OrganizationAdminInviteRevoked,
                "organization-admin-removed" => UserEventType.OrganizationAdminRemoved,
                "organization-avatar-update" => UserEventType.OrganizationAvatarUpdate,
                "organization-create" => UserEventType.OrganizationCreate,
                "organization-delete" => UserEventType.OrganizationDelete,
                "organization-domain-verification-created" => UserEventType.OrganizationDomainVerificationCreated,
                "organization-domain-verification-deleted" => UserEventType.OrganizationDomainVerificationDeleted,
                "organization-domain-verification-verified" => UserEventType.OrganizationDomainVerificationVerified,
                "organization-dsync-activate" => UserEventType.OrganizationDsyncActivate,
                "organization-dsync-delete" => UserEventType.OrganizationDsyncDelete,
                "organization-dsync-group-delete" => UserEventType.OrganizationDsyncGroupDelete,
                "organization-dsync-group-upsert" => UserEventType.OrganizationDsyncGroupUpsert,
                "organization-dsync-sync-start" => UserEventType.OrganizationDsyncSyncStart,
                "organization-emu-domains-merged" => UserEventType.OrganizationEmuDomainsMerged,
                "organization-emu-team-updated" => UserEventType.OrganizationEmuTeamUpdated,
                "organization-emu-updated" => UserEventType.OrganizationEmuUpdated,
                "organization-mfa-updated" => UserEventType.OrganizationMfaUpdated,
                "organization-name-update" => UserEventType.OrganizationNameUpdate,
                "organization-slug-update" => UserEventType.OrganizationSlugUpdate,
                "organization-sso-adopted" => UserEventType.OrganizationSsoAdopted,
                "organization-sso-deleted" => UserEventType.OrganizationSsoDeleted,
                "organization-sso-enforced" => UserEventType.OrganizationSsoEnforced,
                "organization-sso-new-teams-update" => UserEventType.OrganizationSsoNewTeamsUpdate,
                "organization-team-add" => UserEventType.OrganizationTeamAdd,
                "organization-team-create" => UserEventType.OrganizationTeamCreate,
                "organization-team-delete" => UserEventType.OrganizationTeamDelete,
                "organization-team-dsync-update" => UserEventType.OrganizationTeamDsyncUpdate,
                "organization-team-sso-update" => UserEventType.OrganizationTeamSsoUpdate,
                "organization-update-account-flow-dismissed" => UserEventType.OrganizationUpdateAccountFlowDismissed,
                "organization-update-account-flow-triggered" => UserEventType.OrganizationUpdateAccountFlowTriggered,
                "owner-blocked" => UserEventType.OwnerBlocked,
                "owner-soft-blocked" => UserEventType.OwnerSoftBlocked,
                "owner-soft-unblocked" => UserEventType.OwnerSoftUnblocked,
                "owner-unblocked" => UserEventType.OwnerUnblocked,
                "page-integrity-config-updated" => UserEventType.PageIntegrityConfigUpdated,
                "page-integrity-header-approved" => UserEventType.PageIntegrityHeaderApproved,
                "page-integrity-header-rejected" => UserEventType.PageIntegrityHeaderRejected,
                "page-integrity-inventory-cleared" => UserEventType.PageIntegrityInventoryCleared,
                "page-integrity-resource-approved" => UserEventType.PageIntegrityResourceApproved,
                "page-integrity-resource-deleted" => UserEventType.PageIntegrityResourceDeleted,
                "page-integrity-resource-rejected" => UserEventType.PageIntegrityResourceRejected,
                "page-integrity-script-approval-rule-created" => UserEventType.PageIntegrityScriptApprovalRuleCreated,
                "page-integrity-script-approval-rule-deleted" => UserEventType.PageIntegrityScriptApprovalRuleDeleted,
                "passkey-created" => UserEventType.PasskeyCreated,
                "passkey-deleted" => UserEventType.PasskeyDeleted,
                "passkey-updated" => UserEventType.PasskeyUpdated,
                "passport-access-granted" => UserEventType.PassportAccessGranted,
                "password-protection-disabled" => UserEventType.PasswordProtectionDisabled,
                "password-protection-enabled" => UserEventType.PasswordProtectionEnabled,
                "payment-method-added" => UserEventType.PaymentMethodAdded,
                "payment-method-default-updated" => UserEventType.PaymentMethodDefaultUpdated,
                "payment-method-removed" => UserEventType.PaymentMethodRemoved,
                "perimeter-created" => UserEventType.PerimeterCreated,
                "perimeter-deleted" => UserEventType.PerimeterDeleted,
                "perimeter-renamed" => UserEventType.PerimeterRenamed,
                "perimeter-rolled-back" => UserEventType.PerimeterRolledBack,
                "perimeter-updated" => UserEventType.PerimeterUpdated,
                "plan" => UserEventType.Plan,
                "plan-cancelation-scheduled" => UserEventType.PlanCancelationScheduled,
                "plan-cancelation-unscheduled" => UserEventType.PlanCancelationUnscheduled,
                "preview-deployment-suffix-disabled" => UserEventType.PreviewDeploymentSuffixDisabled,
                "preview-deployment-suffix-enabled" => UserEventType.PreviewDeploymentSuffixEnabled,
                "preview-deployment-suffix-update" => UserEventType.PreviewDeploymentSuffixUpdate,
                "privatelink-endpoint-created" => UserEventType.PrivatelinkEndpointCreated,
                "privatelink-endpoint-deleted" => UserEventType.PrivatelinkEndpointDeleted,
                "privatelink-endpoint-reconciled" => UserEventType.PrivatelinkEndpointReconciled,
                "privatelink-endpoint-updated" => UserEventType.PrivatelinkEndpointUpdated,
                "product-paused" => UserEventType.ProductPaused,
                "product-resumed" => UserEventType.ProductResumed,
                "production-branch-updated" => UserEventType.ProductionBranchUpdated,
                "project-add-alias" => UserEventType.ProjectAddAlias,
                "project-add-redirect" => UserEventType.ProjectAddRedirect,
                "project-affected-projects-deployments-updated" => UserEventType.ProjectAffectedProjectsDeploymentsUpdated,
                "project-alias-configured-change" => UserEventType.ProjectAliasConfiguredChange,
                "project-analytics-disabled" => UserEventType.ProjectAnalyticsDisabled,
                "project-analytics-enabled" => UserEventType.ProjectAnalyticsEnabled,
                "project-auto-assign-custom-production-domains-updated" => UserEventType.ProjectAutoAssignCustomProductionDomainsUpdated,
                "project-automation-bypass" => UserEventType.ProjectAutomationBypass,
                "project-avatar-dark-mode-update" => UserEventType.ProjectAvatarDarkModeUpdate,
                "project-avatar-update" => UserEventType.ProjectAvatarUpdate,
                "project-build-command-updated" => UserEventType.ProjectBuildCommandUpdated,
                "project-build-logs-and-source-protection-updated" => UserEventType.ProjectBuildLogsAndSourceProtectionUpdated,
                "project-build-machine-architecture-updated" => UserEventType.ProjectBuildMachineArchitectureUpdated,
                "project-build-machine-updated" => UserEventType.ProjectBuildMachineUpdated,
                "project-card-widget-preference-updated" => UserEventType.ProjectCardWidgetPreferenceUpdated,
                "project-client-cert-delete" => UserEventType.ProjectClientCertDelete,
                "project-client-cert-upload" => UserEventType.ProjectClientCertUpload,
                "project-connect-configurations" => UserEventType.ProjectConnectConfigurations,
                "project-consolidated-git-commit-status-updated" => UserEventType.ProjectConsolidatedGitCommitStatusUpdated,
                "project-created" => UserEventType.ProjectCreated,
                "project-cron-jobs-toggled" => UserEventType.ProjectCronJobsToggled,
                "project-custom-environment-created" => UserEventType.ProjectCustomEnvironmentCreated,
                "project-custom-environment-deleted" => UserEventType.ProjectCustomEnvironmentDeleted,
                "project-custom-environment-schedules-default-updated" => UserEventType.ProjectCustomEnvironmentSchedulesDefaultUpdated,
                "project-custom-environment-updated" => UserEventType.ProjectCustomEnvironmentUpdated,
                "project-customer-success-code-visibility-updated" => UserEventType.ProjectCustomerSuccessCodeVisibilityUpdated,
                "project-delete" => UserEventType.ProjectDelete,
                "project-deployment-policy-updated" => UserEventType.ProjectDeploymentPolicyUpdated,
                "project-deployment-retention-updated" => UserEventType.ProjectDeploymentRetentionUpdated,
                "project-directory-listing" => UserEventType.ProjectDirectoryListing,
                "project-domain-deleted" => UserEventType.ProjectDomainDeleted,
                "project-domain-moved" => UserEventType.ProjectDomainMoved,
                "project-domain-unverified" => UserEventType.ProjectDomainUnverified,
                "project-domain-updated" => UserEventType.ProjectDomainUpdated,
                "project-domain-verified" => UserEventType.ProjectDomainVerified,
                "project-elastic-concurrency-updated" => UserEventType.ProjectElasticConcurrencyUpdated,
                "project-expiration-locked" => UserEventType.ProjectExpirationLocked,
                "project-expiration-reached" => UserEventType.ProjectExpirationReached,
                "project-expiration-removed" => UserEventType.ProjectExpirationRemoved,
                "project-expiration-scheduled" => UserEventType.ProjectExpirationScheduled,
                "project-expiration-unlocked" => UserEventType.ProjectExpirationUnlocked,
                "project-external-rewrite-caching-updated" => UserEventType.ProjectExternalRewriteCachingUpdated,
                "project-framework-updated" => UserEventType.ProjectFrameworkUpdated,
                "project-function-cpu-memory" => UserEventType.ProjectFunctionCpuMemory,
                "project-function-failover" => UserEventType.ProjectFunctionFailover,
                "project-function-max-duration" => UserEventType.ProjectFunctionMaxDuration,
                "project-function-regions" => UserEventType.ProjectFunctionRegions,
                "project-functions-beta-updated" => UserEventType.ProjectFunctionsBetaUpdated,
                "project-functions-fluid-disabled" => UserEventType.ProjectFunctionsFluidDisabled,
                "project-functions-fluid-enabled" => UserEventType.ProjectFunctionsFluidEnabled,
                "project-git-commit-comments-toggled" => UserEventType.ProjectGitCommitCommentsToggled,
                "project-git-commit-status-toggled" => UserEventType.ProjectGitCommitStatusToggled,
                "project-git-create-deployments-toggled" => UserEventType.ProjectGitCreateDeploymentsToggled,
                "project-git-credential-attestation-created" => UserEventType.ProjectGitCredentialAttestationCreated,
                "project-git-credential-attestation-deleted" => UserEventType.ProjectGitCredentialAttestationDeleted,
                "project-git-credential-bound-created" => UserEventType.ProjectGitCredentialBoundCreated,
                "project-git-credential-bound-deleted" => UserEventType.ProjectGitCredentialBoundDeleted,
                "project-git-credential-bound-updated" => UserEventType.ProjectGitCredentialBoundUpdated,
                "project-git-credential-grant-attestation-revoked" => UserEventType.ProjectGitCredentialGrantAttestationRevoked,
                "project-git-credential-grant-attested" => UserEventType.ProjectGitCredentialGrantAttested,
                "project-git-credential-grant-created" => UserEventType.ProjectGitCredentialGrantCreated,
                "project-git-credential-grant-deleted" => UserEventType.ProjectGitCredentialGrantDeleted,
                "project-git-credential-grant-updated" => UserEventType.ProjectGitCredentialGrantUpdated,
                "project-git-credential-token-minted" => UserEventType.ProjectGitCredentialTokenMinted,
                "project-git-fork-protection-updated" => UserEventType.ProjectGitForkProtectionUpdated,
                "project-git-lfs-toggled" => UserEventType.ProjectGitLfsToggled,
                "project-git-pr-comments-toggled" => UserEventType.ProjectGitPrCommentsToggled,
                "project-git-repository-connected" => UserEventType.ProjectGitRepositoryConnected,
                "project-git-repository-disconnected" => UserEventType.ProjectGitRepositoryDisconnected,
                "project-git-repository-dispatch-events-toggled" => UserEventType.ProjectGitRepositoryDispatchEventsToggled,
                "project-git-require-verified-commits-toggled" => UserEventType.ProjectGitRequireVerifiedCommitsToggled,
                "project-ignored-build-step-updated" => UserEventType.ProjectIgnoredBuildStepUpdated,
                "project-install-command-updated" => UserEventType.ProjectInstallCommandUpdated,
                "project-member-added" => UserEventType.ProjectMemberAdded,
                "project-member-invited" => UserEventType.ProjectMemberInvited,
                "project-member-removed" => UserEventType.ProjectMemberRemoved,
                "project-member-removed-batch" => UserEventType.ProjectMemberRemovedBatch,
                "project-member-updated" => UserEventType.ProjectMemberUpdated,
                "project-move-in-success" => UserEventType.ProjectMoveInSuccess,
                "project-move-out-failed" => UserEventType.ProjectMoveOutFailed,
                "project-move-out-started" => UserEventType.ProjectMoveOutStarted,
                "project-move-out-success" => UserEventType.ProjectMoveOutSuccess,
                "project-name" => UserEventType.ProjectName,
                "project-node-version-updated" => UserEventType.ProjectNodeVersionUpdated,
                "project-oidc-issuer-mode-updated" => UserEventType.ProjectOidcIssuerModeUpdated,
                "project-oidc-token-created" => UserEventType.ProjectOidcTokenCreated,
                "project-options-allowlist" => UserEventType.ProjectOptionsAllowlist,
                "project-output-directory-updated" => UserEventType.ProjectOutputDirectoryUpdated,
                "project-passport-updated" => UserEventType.ProjectPassportUpdated,
                "project-password-protection" => UserEventType.ProjectPasswordProtection,
                "project-paused" => UserEventType.ProjectPaused,
                "project-perimeters-updated" => UserEventType.ProjectPerimetersUpdated,
                "project-preview-deployment-suffix" => UserEventType.ProjectPreviewDeploymentSuffix,
                "project-preview-environment-branch-tracking-updated" => UserEventType.ProjectPreviewEnvironmentBranchTrackingUpdated,
                "project-prioritize-production-builds-updated" => UserEventType.ProjectPrioritizeProductionBuildsUpdated,
                "project-program-enrollment-changed" => UserEventType.ProjectProgramEnrollmentChanged,
                "project-protected-sourcemaps-updated" => UserEventType.ProjectProtectedSourcemapsUpdated,
                "project-remove-vercel-request-headers-updated" => UserEventType.ProjectRemoveVercelRequestHeadersUpdated,
                "project-rollback-description-updated" => UserEventType.ProjectRollbackDescriptionUpdated,
                "project-rolling-release-aborted" => UserEventType.ProjectRollingReleaseAborted,
                "project-rolling-release-approved" => UserEventType.ProjectRollingReleaseApproved,
                "project-rolling-release-completed" => UserEventType.ProjectRollingReleaseCompleted,
                "project-rolling-release-configured" => UserEventType.ProjectRollingReleaseConfigured,
                "project-rolling-release-continued" => UserEventType.ProjectRollingReleaseContinued,
                "project-rolling-release-disabled" => UserEventType.ProjectRollingReleaseDisabled,
                "project-rolling-release-enabled" => UserEventType.ProjectRollingReleaseEnabled,
                "project-rolling-release-paused" => UserEventType.ProjectRollingReleasePaused,
                "project-rolling-release-started" => UserEventType.ProjectRollingReleaseStarted,
                "project-rolling-release-timer" => UserEventType.ProjectRollingReleaseTimer,
                "project-root-directory-updated" => UserEventType.ProjectRootDirectoryUpdated,
                "project-routes-version-promoted" => UserEventType.ProjectRoutesVersionPromoted,
                "project-routes-version-restored" => UserEventType.ProjectRoutesVersionRestored,
                "project-sandbox-config-updated" => UserEventType.ProjectSandboxConfigUpdated,
                "project-sandbox-url-protection-updated" => UserEventType.ProjectSandboxUrlProtectionUpdated,
                "project-skew-protection-allowed-domains-updated" => UserEventType.ProjectSkewProtectionAllowedDomainsUpdated,
                "project-skew-protection-max-age-updated" => UserEventType.ProjectSkewProtectionMaxAgeUpdated,
                "project-skew-protection-threshold-updated" => UserEventType.ProjectSkewProtectionThresholdUpdated,
                "project-source-files-outside-root-directory-updated" => UserEventType.ProjectSourceFilesOutsideRootDirectoryUpdated,
                "project-speed-insights-disabled" => UserEventType.ProjectSpeedInsightsDisabled,
                "project-speed-insights-enabled" => UserEventType.ProjectSpeedInsightsEnabled,
                "project-speed-insights-free-data-started" => UserEventType.ProjectSpeedInsightsFreeDataStarted,
                "project-sso-protection" => UserEventType.ProjectSsoProtection,
                "project-static-ips-updated" => UserEventType.ProjectStaticIpsUpdated,
                "project-transfer-request-accepted" => UserEventType.ProjectTransferRequestAccepted,
                "project-transfer-request-canceled" => UserEventType.ProjectTransferRequestCanceled,
                "project-transfer-request-created" => UserEventType.ProjectTransferRequestCreated,
                "project-transfer-request-rejected" => UserEventType.ProjectTransferRequestRejected,
                "project-transfer-request-rejected-by-destination" => UserEventType.ProjectTransferRequestRejectedByDestination,
                "project-trusted-ips" => UserEventType.ProjectTrustedIps,
                "project-trusted-sources" => UserEventType.ProjectTrustedSources,
                "project-unpaused" => UserEventType.ProjectUnpaused,
                "project-web-analytics-disabled" => UserEventType.ProjectWebAnalyticsDisabled,
                "project-web-analytics-enabled" => UserEventType.ProjectWebAnalyticsEnabled,
                "protected-git-scope-added" => UserEventType.ProtectedGitScopeAdded,
                "protected-git-scope-removed" => UserEventType.ProtectedGitScopeRemoved,
                "repository-ci-env-variable-create" => UserEventType.RepositoryCiEnvVariableCreate,
                "repository-ci-env-variable-delete" => UserEventType.RepositoryCiEnvVariableDelete,
                "repository-ci-env-variable-update" => UserEventType.RepositoryCiEnvVariableUpdate,
                "runtime-cache-purge-all" => UserEventType.RuntimeCachePurgeAll,
                "saml-connection-created" => UserEventType.SamlConnectionCreated,
                "saml-connection-deleted" => UserEventType.SamlConnectionDeleted,
                "saml-idp-material-deleted" => UserEventType.SamlIdpMaterialDeleted,
                "saml-idp-material-pending-set" => UserEventType.SamlIdpMaterialPendingSet,
                "saml-idp-material-set" => UserEventType.SamlIdpMaterialSet,
                "saml-idp-material-system-deleted" => UserEventType.SamlIdpMaterialSystemDeleted,
                "saml-idp-material-system-set" => UserEventType.SamlIdpMaterialSystemSet,
                "saml-login-provider-changed" => UserEventType.SamlLoginProviderChanged,
                "sandbox-ai-gateway-credentials-configured" => UserEventType.SandboxAiGatewayCredentialsConfigured,
                "sandbox-alias-assigned" => UserEventType.SandboxAliasAssigned,
                "sandbox-alias-delete" => UserEventType.SandboxAliasDelete,
                "sandbox-drive-created" => UserEventType.SandboxDriveCreated,
                "sandbox-drive-deleted" => UserEventType.SandboxDriveDeleted,
                "sandbox-drive-snapshot-created" => UserEventType.SandboxDriveSnapshotCreated,
                "sandbox-drive-snapshot-deleted" => UserEventType.SandboxDriveSnapshotDeleted,
                "sandbox-expiry-notification-lead-time-updated" => UserEventType.SandboxExpiryNotificationLeadTimeUpdated,
                "sandbox-npm-credentials-configured" => UserEventType.SandboxNpmCredentialsConfigured,
                "sandbox-processes-updated" => UserEventType.SandboxProcessesUpdated,
                "sandbox-signed-commit-identity-configured" => UserEventType.SandboxSignedCommitIdentityConfigured,
                "sandbox-snapshot-regions-updated" => UserEventType.SandboxSnapshotRegionsUpdated,
                "scale" => UserEventType.Scale,
                "scale-auto" => UserEventType.ScaleAuto,
                "schedule-created" => UserEventType.ScheduleCreated,
                "schedule-deleted" => UserEventType.ScheduleDeleted,
                "schedule-disabled" => UserEventType.ScheduleDisabled,
                "schedule-enabled" => UserEventType.ScheduleEnabled,
                "schedule-invoked" => UserEventType.ScheduleInvoked,
                "schedule-payload-read" => UserEventType.SchedulePayloadRead,
                "schedule-updated" => UserEventType.ScheduleUpdated,
                "secondary-email-added" => UserEventType.SecondaryEmailAdded,
                "secondary-email-removed" => UserEventType.SecondaryEmailRemoved,
                "secondary-email-verified" => UserEventType.SecondaryEmailVerified,
                "secret-add" => UserEventType.SecretAdd,
                "secret-delete" => UserEventType.SecretDelete,
                "secret-rename" => UserEventType.SecretRename,
                "security-list-created" => UserEventType.SecurityListCreated,
                "security-list-deleted" => UserEventType.SecurityListDeleted,
                "security-list-updated" => UserEventType.SecurityListUpdated,
                "security-plus-updated" => UserEventType.SecurityPlusUpdated,
                "set-bio" => UserEventType.SetBio,
                "set-name" => UserEventType.SetName,
                "set-profiles" => UserEventType.SetProfiles,
                "set-scale" => UserEventType.SetScale,
                "shared-env-variable-create" => UserEventType.SharedEnvVariableCreate,
                "shared-env-variable-delete" => UserEventType.SharedEnvVariableDelete,
                "shared-env-variable-read" => UserEventType.SharedEnvVariableRead,
                "shared-env-variable-repo-link" => UserEventType.SharedEnvVariableRepoLink,
                "shared-env-variable-repo-unlink" => UserEventType.SharedEnvVariableRepoUnlink,
                "shared-env-variable-update" => UserEventType.SharedEnvVariableUpdate,
                "show-ip-addresses" => UserEventType.ShowIpAddresses,
                "signup" => UserEventType.Signup,
                "signup-via-bitbucket" => UserEventType.SignupViaBitbucket,
                "signup-via-github" => UserEventType.SignupViaGithub,
                "signup-via-gitlab" => UserEventType.SignupViaGitlab,
                "speed-insights-settings-updated" => UserEventType.SpeedInsightsSettingsUpdated,
                "spend-created" => UserEventType.SpendCreated,
                "spend-deleted" => UserEventType.SpendDeleted,
                "spend-updated" => UserEventType.SpendUpdated,
                "sso-login" => UserEventType.SsoLogin,
                "startup-terms-accepted" => UserEventType.StartupTermsAccepted,
                "storage-accept-tos" => UserEventType.StorageAcceptTos,
                "storage-access-token-set" => UserEventType.StorageAccessTokenSet,
                "storage-accessed-data-browser" => UserEventType.StorageAccessedDataBrowser,
                "storage-connect-project" => UserEventType.StorageConnectProject,
                "storage-create" => UserEventType.StorageCreate,
                "storage-delete" => UserEventType.StorageDelete,
                "storage-disconnect-project" => UserEventType.StorageDisconnectProject,
                "storage-disconnect-projects" => UserEventType.StorageDisconnectProjects,
                "storage-inactive-store-deleted" => UserEventType.StorageInactiveStoreDeleted,
                "storage-reset-credentials" => UserEventType.StorageResetCredentials,
                "storage-resource-repl-command" => UserEventType.StorageResourceReplCommand,
                "storage-set-locked" => UserEventType.StorageSetLocked,
                "storage-transfer-in-success" => UserEventType.StorageTransferInSuccess,
                "storage-transfer-out-success" => UserEventType.StorageTransferOutSuccess,
                "storage-transfer-request-created" => UserEventType.StorageTransferRequestCreated,
                "storage-update" => UserEventType.StorageUpdate,
                "storage-update-project-connection" => UserEventType.StorageUpdateProjectConnection,
                "storage-upgrade-project-connection-to-oidc" => UserEventType.StorageUpgradeProjectConnectionToOidc,
                "storage-view-secret" => UserEventType.StorageViewSecret,
                "strict-connectors" => UserEventType.StrictConnectors,
                "strict-deployment-protection-settings" => UserEventType.StrictDeploymentProtectionSettings,
                "strict-password-protection-settings" => UserEventType.StrictPasswordProtectionSettings,
                "strict-shareable-links" => UserEventType.StrictShareableLinks,
                "subscription-created" => UserEventType.SubscriptionCreated,
                "subscription-product-added" => UserEventType.SubscriptionProductAdded,
                "subscription-product-removed" => UserEventType.SubscriptionProductRemoved,
                "subscription-updated" => UserEventType.SubscriptionUpdated,
                "support-session-created" => UserEventType.SupportSessionCreated,
                "team" => UserEventType.Team,
                "team-agent-billing-migration-decision-changed" => UserEventType.TeamAgentBillingMigrationDecisionChanged,
                "team-avatar-update" => UserEventType.TeamAvatarUpdate,
                "team-collaboration-settings-updated" => UserEventType.TeamCollaborationSettingsUpdated,
                "team-data-cache-user-disabled-updated" => UserEventType.TeamDataCacheUserDisabledUpdated,
                "team-default-build-machine-updated" => UserEventType.TeamDefaultBuildMachineUpdated,
                "team-default-passport-updated" => UserEventType.TeamDefaultPassportUpdated,
                "team-delete" => UserEventType.TeamDelete,
                "team-deployment-policy-updated" => UserEventType.TeamDeploymentPolicyUpdated,
                "team-deployment-storage-high-retention-opt-in" => UserEventType.TeamDeploymentStorageHighRetentionOptIn,
                "team-deployment-storage-retention-opt-out" => UserEventType.TeamDeploymentStorageRetentionOptOut,
                "team-domain-verification-created" => UserEventType.TeamDomainVerificationCreated,
                "team-domain-verification-deleted" => UserEventType.TeamDomainVerificationDeleted,
                "team-domain-verification-verified" => UserEventType.TeamDomainVerificationVerified,
                "team-email-domain-update" => UserEventType.TeamEmailDomainUpdate,
                "team-emu-updated" => UserEventType.TeamEmuUpdated,
                "team-ended-trial" => UserEventType.TeamEndedTrial,
                "team-firewall-config-modified" => UserEventType.TeamFirewallConfigModified,
                "team-firewall-config-promoted" => UserEventType.TeamFirewallConfigPromoted,
                "team-git-repository-dispatch-events-toggled" => UserEventType.TeamGitRepositoryDispatchEventsToggled,
                "team-git-require-verified-commits-toggled" => UserEventType.TeamGitRequireVerifiedCommitsToggled,
                "team-invite-bulk-delete" => UserEventType.TeamInviteBulkDelete,
                "team-invite-code-reset" => UserEventType.TeamInviteCodeReset,
                "team-invite-link-created" => UserEventType.TeamInviteLinkCreated,
                "team-invite-link-deleted" => UserEventType.TeamInviteLinkDeleted,
                "team-ip-blocking-rules-created" => UserEventType.TeamIpBlockingRulesCreated,
                "team-ip-blocking-rules-removed" => UserEventType.TeamIpBlockingRulesRemoved,
                "team-member-add" => UserEventType.TeamMemberAdd,
                "team-member-confirm-request" => UserEventType.TeamMemberConfirmRequest,
                "team-member-decline-request" => UserEventType.TeamMemberDeclineRequest,
                "team-member-delete" => UserEventType.TeamMemberDelete,
                "team-member-entitlement-added" => UserEventType.TeamMemberEntitlementAdded,
                "team-member-entitlement-canceled" => UserEventType.TeamMemberEntitlementCanceled,
                "team-member-entitlement-reactivated" => UserEventType.TeamMemberEntitlementReactivated,
                "team-member-entitlement-removed" => UserEventType.TeamMemberEntitlementRemoved,
                "team-member-join" => UserEventType.TeamMemberJoin,
                "team-member-leave" => UserEventType.TeamMemberLeave,
                "team-member-request-access" => UserEventType.TeamMemberRequestAccess,
                "team-member-role-update" => UserEventType.TeamMemberRoleUpdate,
                "team-member-sso-authorization-attempt" => UserEventType.TeamMemberSsoAuthorizationAttempt,
                "team-mfa-enforcement-updated" => UserEventType.TeamMfaEnforcementUpdated,
                "team-name-update" => UserEventType.TeamNameUpdate,
                "team-paid-invoice" => UserEventType.TeamPaidInvoice,
                "team-program-enrollment-changed" => UserEventType.TeamProgramEnrollmentChanged,
                "team-remote-caching-purge" => UserEventType.TeamRemoteCachingPurge,
                "team-remote-caching-update" => UserEventType.TeamRemoteCachingUpdate,
                "team-runtime-cache-updated" => UserEventType.TeamRuntimeCacheUpdated,
                "team-saml-enforced" => UserEventType.TeamSamlEnforced,
                "team-saml-roles" => UserEventType.TeamSamlRoles,
                "team-slug-update" => UserEventType.TeamSlugUpdate,
                "team-tokens-invalidated" => UserEventType.TeamTokensInvalidated,
                "tracing-configured" => UserEventType.TracingConfigured,
                "tracing-disabled" => UserEventType.TracingDisabled,
                "tracing-paused" => UserEventType.TracingPaused,
                "tracing-resumed" => UserEventType.TracingResumed,
                "unlink-login-connection" => UserEventType.UnlinkLoginConnection,
                "update-account-flow-dismissed" => UserEventType.UpdateAccountFlowDismissed,
                "update-account-flow-triggered" => UserEventType.UpdateAccountFlowTriggered,
                "user-auto-block-configured" => UserEventType.UserAutoBlockConfigured,
                "user-blocked" => UserEventType.UserBlocked,
                "user-delete" => UserEventType.UserDelete,
                "user-delete-requested" => UserEventType.UserDeleteRequested,
                "user-emu-account-archived" => UserEventType.UserEmuAccountArchived,
                "user-emu-account-deleted" => UserEventType.UserEmuAccountDeleted,
                "user-emu-account-recovered" => UserEventType.UserEmuAccountRecovered,
                "user-emu-account-update-opted-in" => UserEventType.UserEmuAccountUpdateOptedIn,
                "user-emu-account-update-opted-out" => UserEventType.UserEmuAccountUpdateOptedOut,
                "user-emu-recovery-email-sent" => UserEventType.UserEmuRecoveryEmailSent,
                "user-emu-recovery-initiated" => UserEventType.UserEmuRecoveryInitiated,
                "user-emu-toggled" => UserEventType.UserEmuToggled,
                "user-landing-page-updated" => UserEventType.UserLandingPageUpdated,
                "user-mfa-challenge-failed" => UserEventType.UserMfaChallengeFailed,
                "user-mfa-challenge-initiated" => UserEventType.UserMfaChallengeInitiated,
                "user-mfa-challenge-verified" => UserEventType.UserMfaChallengeVerified,
                "user-mfa-change-failed" => UserEventType.UserMfaChangeFailed,
                "user-mfa-configuration-updated" => UserEventType.UserMfaConfigurationUpdated,
                "user-mfa-recovery-code-used" => UserEventType.UserMfaRecoveryCodeUsed,
                "user-mfa-recovery-codes-regenerated" => UserEventType.UserMfaRecoveryCodesRegenerated,
                "user-mfa-removed" => UserEventType.UserMfaRemoved,
                "user-mfa-setup-skipped" => UserEventType.UserMfaSetupSkipped,
                "user-mfa-totp-verification-started" => UserEventType.UserMfaTotpVerificationStarted,
                "user-mfa-totp-verified" => UserEventType.UserMfaTotpVerified,
                "user-phone-removed" => UserEventType.UserPhoneRemoved,
                "user-phone-updated" => UserEventType.UserPhoneUpdated,
                "user-primary-email-updated" => UserEventType.UserPrimaryEmailUpdated,
                "user-provider-email-claim-evaluated" => UserEventType.UserProviderEmailClaimEvaluated,
                "user-sudo-mode-removed" => UserEventType.UserSudoModeRemoved,
                "user-token-created" => UserEventType.UserTokenCreated,
                "user-token-deleted" => UserEventType.UserTokenDeleted,
                "user-tokens-deleted" => UserEventType.UserTokensDeleted,
                "user-unblocked" => UserEventType.UserUnblocked,
                "username" => UserEventType.Username,
                "v0-chat-ai-usage" => UserEventType.V0ChatAiUsage,
                "v0-chat-created" => UserEventType.V0ChatCreated,
                "v0-chat-message-sent" => UserEventType.V0ChatMessageSent,
                "v0-migration-payment-confirmed" => UserEventType.V0MigrationPaymentConfirmed,
                "v0-migration-subscription-completed" => UserEventType.V0MigrationSubscriptionCompleted,
                "v0-shared-pool-credit-limit-default-updated" => UserEventType.V0SharedPoolCreditLimitDefaultUpdated,
                "v0-shared-pool-credit-limit-updated" => UserEventType.V0SharedPoolCreditLimitUpdated,
                "vcr-image-deleted" => UserEventType.VcrImageDeleted,
                "vcr-image-pulled" => UserEventType.VcrImagePulled,
                "vcr-image-pushed" => UserEventType.VcrImagePushed,
                "vcr-repository-created" => UserEventType.VcrRepositoryCreated,
                "vcr-repository-deleted" => UserEventType.VcrRepositoryDeleted,
                "vcr-repository-permission-added" => UserEventType.VcrRepositoryPermissionAdded,
                "vcr-repository-permission-removed" => UserEventType.VcrRepositoryPermissionRemoved,
                "vcr-repository-permissions-cleared" => UserEventType.VcrRepositoryPermissionsCleared,
                "vcr-repository-visibility-changed" => UserEventType.VcrRepositoryVisibilityChanged,
                "vercel-agent-elevated-permissions-approved" => UserEventType.VercelAgentElevatedPermissionsApproved,
                "vercel-agent-elevated-permissions-closed" => UserEventType.VercelAgentElevatedPermissionsClosed,
                "vercel-agent-elevated-permissions-denied" => UserEventType.VercelAgentElevatedPermissionsDenied,
                "vercel-agent-elevated-permissions-requested" => UserEventType.VercelAgentElevatedPermissionsRequested,
                "vercel-agent-security-finding-closed" => UserEventType.VercelAgentSecurityFindingClosed,
                "vercel-agent-security-finding-created" => UserEventType.VercelAgentSecurityFindingCreated,
                "vercel-agent-security-finding-dismissed" => UserEventType.VercelAgentSecurityFindingDismissed,
                "vercel-agent-security-finding-fix-applied" => UserEventType.VercelAgentSecurityFindingFixApplied,
                "vercel-agent-security-finding-reopened" => UserEventType.VercelAgentSecurityFindingReopened,
                "vercel-agent-security-finding-resolved" => UserEventType.VercelAgentSecurityFindingResolved,
                "vercel-agent-security-review-policy-deleted" => UserEventType.VercelAgentSecurityReviewPolicyDeleted,
                "vercel-agent-security-review-policy-updated" => UserEventType.VercelAgentSecurityReviewPolicyUpdated,
                "vercel-agent-session-created" => UserEventType.VercelAgentSessionCreated,
                "vercel-agent-team-trial-credits-applied" => UserEventType.VercelAgentTeamTrialCreditsApplied,
                "vercel-app-installation-request-dismissed" => UserEventType.VercelAppInstallationRequestDismissed,
                "vercel-app-installation-requested" => UserEventType.VercelAppInstallationRequested,
                "vercel-app-installation-updated" => UserEventType.VercelAppInstallationUpdated,
                "vercel-app-installed" => UserEventType.VercelAppInstalled,
                "vercel-app-tokens-revoked" => UserEventType.VercelAppTokensRevoked,
                "vercel-app-uninstalled" => UserEventType.VercelAppUninstalled,
                "vercel-ci-repository-github-runners-updated" => UserEventType.VercelCiRepositoryGithubRunnersUpdated,
                "vercel-ci-repository-settings-updated" => UserEventType.VercelCiRepositorySettingsUpdated,
                "vercel-ci-run-approved" => UserEventType.VercelCiRunApproved,
                "vercel-ci-run-canceled" => UserEventType.VercelCiRunCanceled,
                "vercel-ci-task-analysis-created" => UserEventType.VercelCiTaskAnalysisCreated,
                "vercel-postgres-connection-limit-changed" => UserEventType.VercelPostgresConnectionLimitChanged,
                "vercel-postgres-database-created" => UserEventType.VercelPostgresDatabaseCreated,
                "vercel-postgres-database-deleted" => UserEventType.VercelPostgresDatabaseDeleted,
                "vercel-postgres-database-token-created" => UserEventType.VercelPostgresDatabaseTokenCreated,
                "vercel-postgres-pool-tier-changed" => UserEventType.VercelPostgresPoolTierChanged,
                "vercel-postgres-sql-query-executed" => UserEventType.VercelPostgresSqlQueryExecuted,
                "vercel-toolbar" => UserEventType.VercelToolbar,
                "vpc-peering-connection-accepted" => UserEventType.VpcPeeringConnectionAccepted,
                "vpc-peering-connection-deleted" => UserEventType.VpcPeeringConnectionDeleted,
                "vpc-peering-connection-rejected" => UserEventType.VpcPeeringConnectionRejected,
                "vpc-peering-connection-updated" => UserEventType.VpcPeeringConnectionUpdated,
                "vulnerability-banner-dismissed" => UserEventType.VulnerabilityBannerDismissed,
                "web-analytics-summary-subscription-updated" => UserEventType.WebAnalyticsSummarySubscriptionUpdated,
                "web-analytics-tier-updated" => UserEventType.WebAnalyticsTierUpdated,
                "webhook-created" => UserEventType.WebhookCreated,
                "webhook-deleted" => UserEventType.WebhookDeleted,
                "webhook-updated" => UserEventType.WebhookUpdated,
                "workflow-deployment-key-accessed" => UserEventType.WorkflowDeploymentKeyAccessed,
                "workflow-run-reenqueued" => UserEventType.WorkflowRunReenqueued,
                "xaa-updated" => UserEventType.XaaUpdated,
                _ => null,
            };
        }
    }
}