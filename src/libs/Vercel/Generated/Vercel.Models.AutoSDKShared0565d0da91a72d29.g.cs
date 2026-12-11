
#nullable enable

namespace Vercel
{
    /// <summary>
    /// The webhooks events<br/>
    /// Example: deployment.created
    /// </summary>
    public enum AutoSDKShared0565d0da91a72d29
    {
        /// <summary>
        ///
        /// </summary>
        AiGatewayAutoReloadLimitReached,
        /// <summary>
        ///
        /// </summary>
        AiGatewayBalanceDepleted,
        /// <summary>
        ///
        /// </summary>
        AiGatewayBudgetUpdated,
        /// <summary>
        ///
        /// </summary>
        AlertActionTriggered,
        /// <summary>
        ///
        /// </summary>
        AlertsTriggered,
        /// <summary>
        ///
        /// </summary>
        BotidAnomaly,
        /// <summary>
        ///
        /// </summary>
        BudgetReached,
        /// <summary>
        ///
        /// </summary>
        CommentCreated,
        /// <summary>
        ///
        /// </summary>
        CommentDeleted,
        /// <summary>
        ///
        /// </summary>
        CommentMentioned,
        /// <summary>
        ///
        /// </summary>
        CommentReactionAdded,
        /// <summary>
        ///
        /// </summary>
        CommentReactionRemoved,
        /// <summary>
        ///
        /// </summary>
        CommentResolved,
        /// <summary>
        ///
        /// </summary>
        CommentUnresolved,
        /// <summary>
        ///
        /// </summary>
        CommentUpdated,
        /// <summary>
        ///
        /// </summary>
        Deployment,
        /// <summary>
        ///
        /// </summary>
        DeploymentCanceledHyphen,
        /// <summary>
        ///
        /// </summary>
        DeploymentCheckRerequestedHyphen,
        /// <summary>
        ///
        /// </summary>
        DeploymentChecksCompleted,
        /// <summary>
        ///
        /// </summary>
        DeploymentErrorHyphen,
        /// <summary>
        ///
        /// </summary>
        DeploymentPreparedHyphen,
        /// <summary>
        ///
        /// </summary>
        DeploymentReadyHyphen,
        /// <summary>
        ///
        /// </summary>
        DeploymentBlocked,
        /// <summary>
        ///
        /// </summary>
        DeploymentBuildRequested,
        /// <summary>
        ///
        /// </summary>
        DeploymentCanceled,
        /// <summary>
        ///
        /// </summary>
        DeploymentCheckRerequested,
        /// <summary>
        ///
        /// </summary>
        DeploymentCheckrunCancel,
        /// <summary>
        ///
        /// </summary>
        DeploymentCheckrunStart,
        /// <summary>
        ///
        /// </summary>
        DeploymentChecksFailed,
        /// <summary>
        ///
        /// </summary>
        DeploymentChecksSucceeded,
        /// <summary>
        ///
        /// </summary>
        DeploymentCleanup,
        /// <summary>
        ///
        /// </summary>
        DeploymentCreated,
        /// <summary>
        ///
        /// </summary>
        DeploymentError,
        /// <summary>
        ///
        /// </summary>
        DeploymentIntegrationActionCancel,
        /// <summary>
        ///
        /// </summary>
        DeploymentIntegrationActionCleanup,
        /// <summary>
        ///
        /// </summary>
        DeploymentIntegrationActionStart,
        /// <summary>
        ///
        /// </summary>
        DeploymentPromoted,
        /// <summary>
        ///
        /// </summary>
        DeploymentReady,
        /// <summary>
        ///
        /// </summary>
        DeploymentRollback,
        /// <summary>
        ///
        /// </summary>
        DeploymentSucceeded,
        /// <summary>
        ///
        /// </summary>
        DomainCreatedHyphen,
        /// <summary>
        ///
        /// </summary>
        DomainAutoRenewChanged,
        /// <summary>
        ///
        /// </summary>
        DomainCertificateAdd,
        /// <summary>
        ///
        /// </summary>
        DomainCertificateAddFailed,
        /// <summary>
        ///
        /// </summary>
        DomainCertificateDeleted,
        /// <summary>
        ///
        /// </summary>
        DomainCertificateRenew,
        /// <summary>
        ///
        /// </summary>
        DomainCertificateRenewFailed,
        /// <summary>
        ///
        /// </summary>
        DomainCreated,
        /// <summary>
        ///
        /// </summary>
        DomainDnsRecordsChanged,
        /// <summary>
        ///
        /// </summary>
        DomainRenewal,
        /// <summary>
        ///
        /// </summary>
        DomainRenewalFailed,
        /// <summary>
        ///
        /// </summary>
        DomainTransferInCompleted,
        /// <summary>
        ///
        /// </summary>
        DomainTransferInFailed,
        /// <summary>
        ///
        /// </summary>
        DomainTransferInStarted,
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
        FirewallAttack,
        /// <summary>
        ///
        /// </summary>
        FirewallCustomRuleAnomaly,
        /// <summary>
        ///
        /// </summary>
        FirewallSystemRuleAnomaly,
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
        FlagSegmentCreated,
        /// <summary>
        ///
        /// </summary>
        FlagSegmentDeleted,
        /// <summary>
        ///
        /// </summary>
        FlagSegmentUpdated,
        /// <summary>
        ///
        /// </summary>
        FlagUpdated,
        /// <summary>
        ///
        /// </summary>
        FunctionArchivalRequired,
        /// <summary>
        ///
        /// </summary>
        FunctionRemovalRequired,
        /// <summary>
        ///
        /// </summary>
        IntegrationConfigurationPermissionUpdatedHyphen,
        /// <summary>
        ///
        /// </summary>
        IntegrationConfigurationRemovedHyphen,
        /// <summary>
        ///
        /// </summary>
        IntegrationConfigurationScopeChangeConfirmedHyphen,
        /// <summary>
        ///
        /// </summary>
        IntegrationConfigurationPermissionUpgraded,
        /// <summary>
        ///
        /// </summary>
        IntegrationConfigurationRemoved,
        /// <summary>
        ///
        /// </summary>
        IntegrationConfigurationScopeChangeConfirmed,
        /// <summary>
        ///
        /// </summary>
        IntegrationConfigurationTransferred,
        /// <summary>
        ///
        /// </summary>
        IntegrationResourceProjectConnected,
        /// <summary>
        ///
        /// </summary>
        IntegrationResourceProjectDisconnected,
        /// <summary>
        ///
        /// </summary>
        MarketplaceInvoiceCreated,
        /// <summary>
        ///
        /// </summary>
        MarketplaceInvoiceNotpaid,
        /// <summary>
        ///
        /// </summary>
        MarketplaceInvoiceOverdue,
        /// <summary>
        ///
        /// </summary>
        MarketplaceInvoicePaid,
        /// <summary>
        ///
        /// </summary>
        MarketplaceInvoiceRefunded,
        /// <summary>
        ///
        /// </summary>
        MarketplaceMemberChanged,
        /// <summary>
        ///
        /// </summary>
        MessageCreated,
        /// <summary>
        ///
        /// </summary>
        MessageDeleted,
        /// <summary>
        ///
        /// </summary>
        MessageMentioned,
        /// <summary>
        ///
        /// </summary>
        MessageReactionAdded,
        /// <summary>
        ///
        /// </summary>
        MessageReactionRemoved,
        /// <summary>
        ///
        /// </summary>
        MessageUpdated,
        /// <summary>
        ///
        /// </summary>
        ObservabilityAnomaly,
        /// <summary>
        ///
        /// </summary>
        ObservabilityAnomalyError,
        /// <summary>
        ///
        /// </summary>
        ObservabilityErrorAnomaly,
        /// <summary>
        ///
        /// </summary>
        ObservabilityUsageAnomaly,
        /// <summary>
        ///
        /// </summary>
        PageIntegrityConnectSrcDetected,
        /// <summary>
        ///
        /// </summary>
        PageIntegrityHeaderChanged,
        /// <summary>
        ///
        /// </summary>
        PageIntegrityRuntimeWarningDetected,
        /// <summary>
        ///
        /// </summary>
        PageIntegrityScriptChanged,
        /// <summary>
        ///
        /// </summary>
        PageIntegrityScriptDetected,
        /// <summary>
        ///
        /// </summary>
        ProjectCreatedHyphen,
        /// <summary>
        ///
        /// </summary>
        ProjectRemovedHyphen,
        /// <summary>
        ///
        /// </summary>
        ProjectCreated,
        /// <summary>
        ///
        /// </summary>
        ProjectDomainCreated,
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
        ProjectEnvVariableCreated,
        /// <summary>
        ///
        /// </summary>
        ProjectEnvVariableDeleted,
        /// <summary>
        ///
        /// </summary>
        ProjectEnvVariableUpdated,
        /// <summary>
        ///
        /// </summary>
        ProjectRemoved,
        /// <summary>
        ///
        /// </summary>
        ProjectRenamed,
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
        ProjectRollingReleaseStarted,
        /// <summary>
        ///
        /// </summary>
        SandboxSessionExpiring,
        /// <summary>
        ///
        /// </summary>
        SandboxSessionStarted,
        /// <summary>
        ///
        /// </summary>
        SandboxSessionStopped,
        /// <summary>
        ///
        /// </summary>
        TestWebhook,
        /// <summary>
        ///
        /// </summary>
        ThreadResolved,
        /// <summary>
        ///
        /// </summary>
        ThreadUnresolved,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AutoSDKShared0565d0da91a72d29Extensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared0565d0da91a72d29 value)
        {
            return value switch
            {
                AutoSDKShared0565d0da91a72d29.AiGatewayAutoReloadLimitReached => "ai-gateway.auto-reload.limit-reached",
                AutoSDKShared0565d0da91a72d29.AiGatewayBalanceDepleted => "ai-gateway.balance-depleted",
                AutoSDKShared0565d0da91a72d29.AiGatewayBudgetUpdated => "ai-gateway.budget.updated",
                AutoSDKShared0565d0da91a72d29.AlertActionTriggered => "alert.action_triggered",
                AutoSDKShared0565d0da91a72d29.AlertsTriggered => "alerts.triggered",
                AutoSDKShared0565d0da91a72d29.BotidAnomaly => "botid.anomaly",
                AutoSDKShared0565d0da91a72d29.BudgetReached => "budget.reached",
                AutoSDKShared0565d0da91a72d29.CommentCreated => "comment.created",
                AutoSDKShared0565d0da91a72d29.CommentDeleted => "comment.deleted",
                AutoSDKShared0565d0da91a72d29.CommentMentioned => "comment.mentioned",
                AutoSDKShared0565d0da91a72d29.CommentReactionAdded => "comment.reaction-added",
                AutoSDKShared0565d0da91a72d29.CommentReactionRemoved => "comment.reaction-removed",
                AutoSDKShared0565d0da91a72d29.CommentResolved => "comment.resolved",
                AutoSDKShared0565d0da91a72d29.CommentUnresolved => "comment.unresolved",
                AutoSDKShared0565d0da91a72d29.CommentUpdated => "comment.updated",
                AutoSDKShared0565d0da91a72d29.Deployment => "deployment",
                AutoSDKShared0565d0da91a72d29.DeploymentCanceledHyphen => "deployment-canceled",
                AutoSDKShared0565d0da91a72d29.DeploymentCheckRerequestedHyphen => "deployment-check-rerequested",
                AutoSDKShared0565d0da91a72d29.DeploymentChecksCompleted => "deployment-checks-completed",
                AutoSDKShared0565d0da91a72d29.DeploymentErrorHyphen => "deployment-error",
                AutoSDKShared0565d0da91a72d29.DeploymentPreparedHyphen => "deployment-prepared",
                AutoSDKShared0565d0da91a72d29.DeploymentReadyHyphen => "deployment-ready",
                AutoSDKShared0565d0da91a72d29.DeploymentBlocked => "deployment.blocked",
                AutoSDKShared0565d0da91a72d29.DeploymentBuildRequested => "deployment.build-requested",
                AutoSDKShared0565d0da91a72d29.DeploymentCanceled => "deployment.canceled",
                AutoSDKShared0565d0da91a72d29.DeploymentCheckRerequested => "deployment.check-rerequested",
                AutoSDKShared0565d0da91a72d29.DeploymentCheckrunCancel => "deployment.checkrun.cancel",
                AutoSDKShared0565d0da91a72d29.DeploymentCheckrunStart => "deployment.checkrun.start",
                AutoSDKShared0565d0da91a72d29.DeploymentChecksFailed => "deployment.checks.failed",
                AutoSDKShared0565d0da91a72d29.DeploymentChecksSucceeded => "deployment.checks.succeeded",
                AutoSDKShared0565d0da91a72d29.DeploymentCleanup => "deployment.cleanup",
                AutoSDKShared0565d0da91a72d29.DeploymentCreated => "deployment.created",
                AutoSDKShared0565d0da91a72d29.DeploymentError => "deployment.error",
                AutoSDKShared0565d0da91a72d29.DeploymentIntegrationActionCancel => "deployment.integration.action.cancel",
                AutoSDKShared0565d0da91a72d29.DeploymentIntegrationActionCleanup => "deployment.integration.action.cleanup",
                AutoSDKShared0565d0da91a72d29.DeploymentIntegrationActionStart => "deployment.integration.action.start",
                AutoSDKShared0565d0da91a72d29.DeploymentPromoted => "deployment.promoted",
                AutoSDKShared0565d0da91a72d29.DeploymentReady => "deployment.ready",
                AutoSDKShared0565d0da91a72d29.DeploymentRollback => "deployment.rollback",
                AutoSDKShared0565d0da91a72d29.DeploymentSucceeded => "deployment.succeeded",
                AutoSDKShared0565d0da91a72d29.DomainCreatedHyphen => "domain-created",
                AutoSDKShared0565d0da91a72d29.DomainAutoRenewChanged => "domain.auto-renew.changed",
                AutoSDKShared0565d0da91a72d29.DomainCertificateAdd => "domain.certificate.add",
                AutoSDKShared0565d0da91a72d29.DomainCertificateAddFailed => "domain.certificate.add.failed",
                AutoSDKShared0565d0da91a72d29.DomainCertificateDeleted => "domain.certificate.deleted",
                AutoSDKShared0565d0da91a72d29.DomainCertificateRenew => "domain.certificate.renew",
                AutoSDKShared0565d0da91a72d29.DomainCertificateRenewFailed => "domain.certificate.renew.failed",
                AutoSDKShared0565d0da91a72d29.DomainCreated => "domain.created",
                AutoSDKShared0565d0da91a72d29.DomainDnsRecordsChanged => "domain.dns.records.changed",
                AutoSDKShared0565d0da91a72d29.DomainRenewal => "domain.renewal",
                AutoSDKShared0565d0da91a72d29.DomainRenewalFailed => "domain.renewal.failed",
                AutoSDKShared0565d0da91a72d29.DomainTransferInCompleted => "domain.transfer-in.completed",
                AutoSDKShared0565d0da91a72d29.DomainTransferInFailed => "domain.transfer-in.failed",
                AutoSDKShared0565d0da91a72d29.DomainTransferInStarted => "domain.transfer-in.started",
                AutoSDKShared0565d0da91a72d29.EdgeConfigCreated => "edge-config.created",
                AutoSDKShared0565d0da91a72d29.EdgeConfigDeleted => "edge-config.deleted",
                AutoSDKShared0565d0da91a72d29.EdgeConfigItemsUpdated => "edge-config.items.updated",
                AutoSDKShared0565d0da91a72d29.FirewallAttack => "firewall.attack",
                AutoSDKShared0565d0da91a72d29.FirewallCustomRuleAnomaly => "firewall.custom-rule-anomaly",
                AutoSDKShared0565d0da91a72d29.FirewallSystemRuleAnomaly => "firewall.system-rule-anomaly",
                AutoSDKShared0565d0da91a72d29.FlagCreated => "flag.created",
                AutoSDKShared0565d0da91a72d29.FlagDeleted => "flag.deleted",
                AutoSDKShared0565d0da91a72d29.FlagSegmentCreated => "flag.segment.created",
                AutoSDKShared0565d0da91a72d29.FlagSegmentDeleted => "flag.segment.deleted",
                AutoSDKShared0565d0da91a72d29.FlagSegmentUpdated => "flag.segment.updated",
                AutoSDKShared0565d0da91a72d29.FlagUpdated => "flag.updated",
                AutoSDKShared0565d0da91a72d29.FunctionArchivalRequired => "function.archival-required",
                AutoSDKShared0565d0da91a72d29.FunctionRemovalRequired => "function.removal-required",
                AutoSDKShared0565d0da91a72d29.IntegrationConfigurationPermissionUpdatedHyphen => "integration-configuration-permission-updated",
                AutoSDKShared0565d0da91a72d29.IntegrationConfigurationRemovedHyphen => "integration-configuration-removed",
                AutoSDKShared0565d0da91a72d29.IntegrationConfigurationScopeChangeConfirmedHyphen => "integration-configuration-scope-change-confirmed",
                AutoSDKShared0565d0da91a72d29.IntegrationConfigurationPermissionUpgraded => "integration-configuration.permission-upgraded",
                AutoSDKShared0565d0da91a72d29.IntegrationConfigurationRemoved => "integration-configuration.removed",
                AutoSDKShared0565d0da91a72d29.IntegrationConfigurationScopeChangeConfirmed => "integration-configuration.scope-change-confirmed",
                AutoSDKShared0565d0da91a72d29.IntegrationConfigurationTransferred => "integration-configuration.transferred",
                AutoSDKShared0565d0da91a72d29.IntegrationResourceProjectConnected => "integration-resource.project-connected",
                AutoSDKShared0565d0da91a72d29.IntegrationResourceProjectDisconnected => "integration-resource.project-disconnected",
                AutoSDKShared0565d0da91a72d29.MarketplaceInvoiceCreated => "marketplace.invoice.created",
                AutoSDKShared0565d0da91a72d29.MarketplaceInvoiceNotpaid => "marketplace.invoice.notpaid",
                AutoSDKShared0565d0da91a72d29.MarketplaceInvoiceOverdue => "marketplace.invoice.overdue",
                AutoSDKShared0565d0da91a72d29.MarketplaceInvoicePaid => "marketplace.invoice.paid",
                AutoSDKShared0565d0da91a72d29.MarketplaceInvoiceRefunded => "marketplace.invoice.refunded",
                AutoSDKShared0565d0da91a72d29.MarketplaceMemberChanged => "marketplace.member.changed",
                AutoSDKShared0565d0da91a72d29.MessageCreated => "message.created",
                AutoSDKShared0565d0da91a72d29.MessageDeleted => "message.deleted",
                AutoSDKShared0565d0da91a72d29.MessageMentioned => "message.mentioned",
                AutoSDKShared0565d0da91a72d29.MessageReactionAdded => "message.reaction-added",
                AutoSDKShared0565d0da91a72d29.MessageReactionRemoved => "message.reaction-removed",
                AutoSDKShared0565d0da91a72d29.MessageUpdated => "message.updated",
                AutoSDKShared0565d0da91a72d29.ObservabilityAnomaly => "observability.anomaly",
                AutoSDKShared0565d0da91a72d29.ObservabilityAnomalyError => "observability.anomaly-error",
                AutoSDKShared0565d0da91a72d29.ObservabilityErrorAnomaly => "observability.error-anomaly",
                AutoSDKShared0565d0da91a72d29.ObservabilityUsageAnomaly => "observability.usage-anomaly",
                AutoSDKShared0565d0da91a72d29.PageIntegrityConnectSrcDetected => "page-integrity.connect-src.detected",
                AutoSDKShared0565d0da91a72d29.PageIntegrityHeaderChanged => "page-integrity.header.changed",
                AutoSDKShared0565d0da91a72d29.PageIntegrityRuntimeWarningDetected => "page-integrity.runtime-warning.detected",
                AutoSDKShared0565d0da91a72d29.PageIntegrityScriptChanged => "page-integrity.script.changed",
                AutoSDKShared0565d0da91a72d29.PageIntegrityScriptDetected => "page-integrity.script.detected",
                AutoSDKShared0565d0da91a72d29.ProjectCreatedHyphen => "project-created",
                AutoSDKShared0565d0da91a72d29.ProjectRemovedHyphen => "project-removed",
                AutoSDKShared0565d0da91a72d29.ProjectCreated => "project.created",
                AutoSDKShared0565d0da91a72d29.ProjectDomainCreated => "project.domain.created",
                AutoSDKShared0565d0da91a72d29.ProjectDomainDeleted => "project.domain.deleted",
                AutoSDKShared0565d0da91a72d29.ProjectDomainMoved => "project.domain.moved",
                AutoSDKShared0565d0da91a72d29.ProjectDomainUnverified => "project.domain.unverified",
                AutoSDKShared0565d0da91a72d29.ProjectDomainUpdated => "project.domain.updated",
                AutoSDKShared0565d0da91a72d29.ProjectDomainVerified => "project.domain.verified",
                AutoSDKShared0565d0da91a72d29.ProjectEnvVariableCreated => "project.env-variable.created",
                AutoSDKShared0565d0da91a72d29.ProjectEnvVariableDeleted => "project.env-variable.deleted",
                AutoSDKShared0565d0da91a72d29.ProjectEnvVariableUpdated => "project.env-variable.updated",
                AutoSDKShared0565d0da91a72d29.ProjectRemoved => "project.removed",
                AutoSDKShared0565d0da91a72d29.ProjectRenamed => "project.renamed",
                AutoSDKShared0565d0da91a72d29.ProjectRollingReleaseAborted => "project.rolling-release.aborted",
                AutoSDKShared0565d0da91a72d29.ProjectRollingReleaseApproved => "project.rolling-release.approved",
                AutoSDKShared0565d0da91a72d29.ProjectRollingReleaseCompleted => "project.rolling-release.completed",
                AutoSDKShared0565d0da91a72d29.ProjectRollingReleaseStarted => "project.rolling-release.started",
                AutoSDKShared0565d0da91a72d29.SandboxSessionExpiring => "sandbox.session.expiring",
                AutoSDKShared0565d0da91a72d29.SandboxSessionStarted => "sandbox.session.started",
                AutoSDKShared0565d0da91a72d29.SandboxSessionStopped => "sandbox.session.stopped",
                AutoSDKShared0565d0da91a72d29.TestWebhook => "test-webhook",
                AutoSDKShared0565d0da91a72d29.ThreadResolved => "thread.resolved",
                AutoSDKShared0565d0da91a72d29.ThreadUnresolved => "thread.unresolved",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared0565d0da91a72d29? ToEnum(string value)
        {
            return value switch
            {
                "ai-gateway.auto-reload.limit-reached" => AutoSDKShared0565d0da91a72d29.AiGatewayAutoReloadLimitReached,
                "ai-gateway.balance-depleted" => AutoSDKShared0565d0da91a72d29.AiGatewayBalanceDepleted,
                "ai-gateway.budget.updated" => AutoSDKShared0565d0da91a72d29.AiGatewayBudgetUpdated,
                "alert.action_triggered" => AutoSDKShared0565d0da91a72d29.AlertActionTriggered,
                "alerts.triggered" => AutoSDKShared0565d0da91a72d29.AlertsTriggered,
                "botid.anomaly" => AutoSDKShared0565d0da91a72d29.BotidAnomaly,
                "budget.reached" => AutoSDKShared0565d0da91a72d29.BudgetReached,
                "comment.created" => AutoSDKShared0565d0da91a72d29.CommentCreated,
                "comment.deleted" => AutoSDKShared0565d0da91a72d29.CommentDeleted,
                "comment.mentioned" => AutoSDKShared0565d0da91a72d29.CommentMentioned,
                "comment.reaction-added" => AutoSDKShared0565d0da91a72d29.CommentReactionAdded,
                "comment.reaction-removed" => AutoSDKShared0565d0da91a72d29.CommentReactionRemoved,
                "comment.resolved" => AutoSDKShared0565d0da91a72d29.CommentResolved,
                "comment.unresolved" => AutoSDKShared0565d0da91a72d29.CommentUnresolved,
                "comment.updated" => AutoSDKShared0565d0da91a72d29.CommentUpdated,
                "deployment" => AutoSDKShared0565d0da91a72d29.Deployment,
                "deployment-canceled" => AutoSDKShared0565d0da91a72d29.DeploymentCanceledHyphen,
                "deployment-check-rerequested" => AutoSDKShared0565d0da91a72d29.DeploymentCheckRerequestedHyphen,
                "deployment-checks-completed" => AutoSDKShared0565d0da91a72d29.DeploymentChecksCompleted,
                "deployment-error" => AutoSDKShared0565d0da91a72d29.DeploymentErrorHyphen,
                "deployment-prepared" => AutoSDKShared0565d0da91a72d29.DeploymentPreparedHyphen,
                "deployment-ready" => AutoSDKShared0565d0da91a72d29.DeploymentReadyHyphen,
                "deployment.blocked" => AutoSDKShared0565d0da91a72d29.DeploymentBlocked,
                "deployment.build-requested" => AutoSDKShared0565d0da91a72d29.DeploymentBuildRequested,
                "deployment.canceled" => AutoSDKShared0565d0da91a72d29.DeploymentCanceled,
                "deployment.check-rerequested" => AutoSDKShared0565d0da91a72d29.DeploymentCheckRerequested,
                "deployment.checkrun.cancel" => AutoSDKShared0565d0da91a72d29.DeploymentCheckrunCancel,
                "deployment.checkrun.start" => AutoSDKShared0565d0da91a72d29.DeploymentCheckrunStart,
                "deployment.checks.failed" => AutoSDKShared0565d0da91a72d29.DeploymentChecksFailed,
                "deployment.checks.succeeded" => AutoSDKShared0565d0da91a72d29.DeploymentChecksSucceeded,
                "deployment.cleanup" => AutoSDKShared0565d0da91a72d29.DeploymentCleanup,
                "deployment.created" => AutoSDKShared0565d0da91a72d29.DeploymentCreated,
                "deployment.error" => AutoSDKShared0565d0da91a72d29.DeploymentError,
                "deployment.integration.action.cancel" => AutoSDKShared0565d0da91a72d29.DeploymentIntegrationActionCancel,
                "deployment.integration.action.cleanup" => AutoSDKShared0565d0da91a72d29.DeploymentIntegrationActionCleanup,
                "deployment.integration.action.start" => AutoSDKShared0565d0da91a72d29.DeploymentIntegrationActionStart,
                "deployment.promoted" => AutoSDKShared0565d0da91a72d29.DeploymentPromoted,
                "deployment.ready" => AutoSDKShared0565d0da91a72d29.DeploymentReady,
                "deployment.rollback" => AutoSDKShared0565d0da91a72d29.DeploymentRollback,
                "deployment.succeeded" => AutoSDKShared0565d0da91a72d29.DeploymentSucceeded,
                "domain-created" => AutoSDKShared0565d0da91a72d29.DomainCreatedHyphen,
                "domain.auto-renew.changed" => AutoSDKShared0565d0da91a72d29.DomainAutoRenewChanged,
                "domain.certificate.add" => AutoSDKShared0565d0da91a72d29.DomainCertificateAdd,
                "domain.certificate.add.failed" => AutoSDKShared0565d0da91a72d29.DomainCertificateAddFailed,
                "domain.certificate.deleted" => AutoSDKShared0565d0da91a72d29.DomainCertificateDeleted,
                "domain.certificate.renew" => AutoSDKShared0565d0da91a72d29.DomainCertificateRenew,
                "domain.certificate.renew.failed" => AutoSDKShared0565d0da91a72d29.DomainCertificateRenewFailed,
                "domain.created" => AutoSDKShared0565d0da91a72d29.DomainCreated,
                "domain.dns.records.changed" => AutoSDKShared0565d0da91a72d29.DomainDnsRecordsChanged,
                "domain.renewal" => AutoSDKShared0565d0da91a72d29.DomainRenewal,
                "domain.renewal.failed" => AutoSDKShared0565d0da91a72d29.DomainRenewalFailed,
                "domain.transfer-in.completed" => AutoSDKShared0565d0da91a72d29.DomainTransferInCompleted,
                "domain.transfer-in.failed" => AutoSDKShared0565d0da91a72d29.DomainTransferInFailed,
                "domain.transfer-in.started" => AutoSDKShared0565d0da91a72d29.DomainTransferInStarted,
                "edge-config.created" => AutoSDKShared0565d0da91a72d29.EdgeConfigCreated,
                "edge-config.deleted" => AutoSDKShared0565d0da91a72d29.EdgeConfigDeleted,
                "edge-config.items.updated" => AutoSDKShared0565d0da91a72d29.EdgeConfigItemsUpdated,
                "firewall.attack" => AutoSDKShared0565d0da91a72d29.FirewallAttack,
                "firewall.custom-rule-anomaly" => AutoSDKShared0565d0da91a72d29.FirewallCustomRuleAnomaly,
                "firewall.system-rule-anomaly" => AutoSDKShared0565d0da91a72d29.FirewallSystemRuleAnomaly,
                "flag.created" => AutoSDKShared0565d0da91a72d29.FlagCreated,
                "flag.deleted" => AutoSDKShared0565d0da91a72d29.FlagDeleted,
                "flag.segment.created" => AutoSDKShared0565d0da91a72d29.FlagSegmentCreated,
                "flag.segment.deleted" => AutoSDKShared0565d0da91a72d29.FlagSegmentDeleted,
                "flag.segment.updated" => AutoSDKShared0565d0da91a72d29.FlagSegmentUpdated,
                "flag.updated" => AutoSDKShared0565d0da91a72d29.FlagUpdated,
                "function.archival-required" => AutoSDKShared0565d0da91a72d29.FunctionArchivalRequired,
                "function.removal-required" => AutoSDKShared0565d0da91a72d29.FunctionRemovalRequired,
                "integration-configuration-permission-updated" => AutoSDKShared0565d0da91a72d29.IntegrationConfigurationPermissionUpdatedHyphen,
                "integration-configuration-removed" => AutoSDKShared0565d0da91a72d29.IntegrationConfigurationRemovedHyphen,
                "integration-configuration-scope-change-confirmed" => AutoSDKShared0565d0da91a72d29.IntegrationConfigurationScopeChangeConfirmedHyphen,
                "integration-configuration.permission-upgraded" => AutoSDKShared0565d0da91a72d29.IntegrationConfigurationPermissionUpgraded,
                "integration-configuration.removed" => AutoSDKShared0565d0da91a72d29.IntegrationConfigurationRemoved,
                "integration-configuration.scope-change-confirmed" => AutoSDKShared0565d0da91a72d29.IntegrationConfigurationScopeChangeConfirmed,
                "integration-configuration.transferred" => AutoSDKShared0565d0da91a72d29.IntegrationConfigurationTransferred,
                "integration-resource.project-connected" => AutoSDKShared0565d0da91a72d29.IntegrationResourceProjectConnected,
                "integration-resource.project-disconnected" => AutoSDKShared0565d0da91a72d29.IntegrationResourceProjectDisconnected,
                "marketplace.invoice.created" => AutoSDKShared0565d0da91a72d29.MarketplaceInvoiceCreated,
                "marketplace.invoice.notpaid" => AutoSDKShared0565d0da91a72d29.MarketplaceInvoiceNotpaid,
                "marketplace.invoice.overdue" => AutoSDKShared0565d0da91a72d29.MarketplaceInvoiceOverdue,
                "marketplace.invoice.paid" => AutoSDKShared0565d0da91a72d29.MarketplaceInvoicePaid,
                "marketplace.invoice.refunded" => AutoSDKShared0565d0da91a72d29.MarketplaceInvoiceRefunded,
                "marketplace.member.changed" => AutoSDKShared0565d0da91a72d29.MarketplaceMemberChanged,
                "message.created" => AutoSDKShared0565d0da91a72d29.MessageCreated,
                "message.deleted" => AutoSDKShared0565d0da91a72d29.MessageDeleted,
                "message.mentioned" => AutoSDKShared0565d0da91a72d29.MessageMentioned,
                "message.reaction-added" => AutoSDKShared0565d0da91a72d29.MessageReactionAdded,
                "message.reaction-removed" => AutoSDKShared0565d0da91a72d29.MessageReactionRemoved,
                "message.updated" => AutoSDKShared0565d0da91a72d29.MessageUpdated,
                "observability.anomaly" => AutoSDKShared0565d0da91a72d29.ObservabilityAnomaly,
                "observability.anomaly-error" => AutoSDKShared0565d0da91a72d29.ObservabilityAnomalyError,
                "observability.error-anomaly" => AutoSDKShared0565d0da91a72d29.ObservabilityErrorAnomaly,
                "observability.usage-anomaly" => AutoSDKShared0565d0da91a72d29.ObservabilityUsageAnomaly,
                "page-integrity.connect-src.detected" => AutoSDKShared0565d0da91a72d29.PageIntegrityConnectSrcDetected,
                "page-integrity.header.changed" => AutoSDKShared0565d0da91a72d29.PageIntegrityHeaderChanged,
                "page-integrity.runtime-warning.detected" => AutoSDKShared0565d0da91a72d29.PageIntegrityRuntimeWarningDetected,
                "page-integrity.script.changed" => AutoSDKShared0565d0da91a72d29.PageIntegrityScriptChanged,
                "page-integrity.script.detected" => AutoSDKShared0565d0da91a72d29.PageIntegrityScriptDetected,
                "project-created" => AutoSDKShared0565d0da91a72d29.ProjectCreatedHyphen,
                "project-removed" => AutoSDKShared0565d0da91a72d29.ProjectRemovedHyphen,
                "project.created" => AutoSDKShared0565d0da91a72d29.ProjectCreated,
                "project.domain.created" => AutoSDKShared0565d0da91a72d29.ProjectDomainCreated,
                "project.domain.deleted" => AutoSDKShared0565d0da91a72d29.ProjectDomainDeleted,
                "project.domain.moved" => AutoSDKShared0565d0da91a72d29.ProjectDomainMoved,
                "project.domain.unverified" => AutoSDKShared0565d0da91a72d29.ProjectDomainUnverified,
                "project.domain.updated" => AutoSDKShared0565d0da91a72d29.ProjectDomainUpdated,
                "project.domain.verified" => AutoSDKShared0565d0da91a72d29.ProjectDomainVerified,
                "project.env-variable.created" => AutoSDKShared0565d0da91a72d29.ProjectEnvVariableCreated,
                "project.env-variable.deleted" => AutoSDKShared0565d0da91a72d29.ProjectEnvVariableDeleted,
                "project.env-variable.updated" => AutoSDKShared0565d0da91a72d29.ProjectEnvVariableUpdated,
                "project.removed" => AutoSDKShared0565d0da91a72d29.ProjectRemoved,
                "project.renamed" => AutoSDKShared0565d0da91a72d29.ProjectRenamed,
                "project.rolling-release.aborted" => AutoSDKShared0565d0da91a72d29.ProjectRollingReleaseAborted,
                "project.rolling-release.approved" => AutoSDKShared0565d0da91a72d29.ProjectRollingReleaseApproved,
                "project.rolling-release.completed" => AutoSDKShared0565d0da91a72d29.ProjectRollingReleaseCompleted,
                "project.rolling-release.started" => AutoSDKShared0565d0da91a72d29.ProjectRollingReleaseStarted,
                "sandbox.session.expiring" => AutoSDKShared0565d0da91a72d29.SandboxSessionExpiring,
                "sandbox.session.started" => AutoSDKShared0565d0da91a72d29.SandboxSessionStarted,
                "sandbox.session.stopped" => AutoSDKShared0565d0da91a72d29.SandboxSessionStopped,
                "test-webhook" => AutoSDKShared0565d0da91a72d29.TestWebhook,
                "thread.resolved" => AutoSDKShared0565d0da91a72d29.ThreadResolved,
                "thread.unresolved" => AutoSDKShared0565d0da91a72d29.ThreadUnresolved,
                _ => null,
            };
        }
    }
}