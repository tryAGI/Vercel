
#nullable enable

namespace Vercel
{
    /// <summary>
    /// The webhooks events<br/>
    /// Example: deployment.created
    /// </summary>
    public enum AutoSDKShared0237788514164b73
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
        ProjectConnectionCreated,
        /// <summary>
        ///
        /// </summary>
        ProjectConnectionDeleted,
        /// <summary>
        ///
        /// </summary>
        ProjectConnectionUpdated,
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
    public static class AutoSDKShared0237788514164b73Extensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoSDKShared0237788514164b73 value)
        {
            return value switch
            {
                AutoSDKShared0237788514164b73.AiGatewayAutoReloadLimitReached => "ai-gateway.auto-reload.limit-reached",
                AutoSDKShared0237788514164b73.AiGatewayBalanceDepleted => "ai-gateway.balance-depleted",
                AutoSDKShared0237788514164b73.AiGatewayBudgetUpdated => "ai-gateway.budget.updated",
                AutoSDKShared0237788514164b73.AlertActionTriggered => "alert.action_triggered",
                AutoSDKShared0237788514164b73.AlertsTriggered => "alerts.triggered",
                AutoSDKShared0237788514164b73.BotidAnomaly => "botid.anomaly",
                AutoSDKShared0237788514164b73.BudgetReached => "budget.reached",
                AutoSDKShared0237788514164b73.CommentCreated => "comment.created",
                AutoSDKShared0237788514164b73.CommentDeleted => "comment.deleted",
                AutoSDKShared0237788514164b73.CommentMentioned => "comment.mentioned",
                AutoSDKShared0237788514164b73.CommentReactionAdded => "comment.reaction-added",
                AutoSDKShared0237788514164b73.CommentReactionRemoved => "comment.reaction-removed",
                AutoSDKShared0237788514164b73.CommentResolved => "comment.resolved",
                AutoSDKShared0237788514164b73.CommentUnresolved => "comment.unresolved",
                AutoSDKShared0237788514164b73.CommentUpdated => "comment.updated",
                AutoSDKShared0237788514164b73.Deployment => "deployment",
                AutoSDKShared0237788514164b73.DeploymentCanceledHyphen => "deployment-canceled",
                AutoSDKShared0237788514164b73.DeploymentCheckRerequestedHyphen => "deployment-check-rerequested",
                AutoSDKShared0237788514164b73.DeploymentChecksCompleted => "deployment-checks-completed",
                AutoSDKShared0237788514164b73.DeploymentErrorHyphen => "deployment-error",
                AutoSDKShared0237788514164b73.DeploymentPreparedHyphen => "deployment-prepared",
                AutoSDKShared0237788514164b73.DeploymentReadyHyphen => "deployment-ready",
                AutoSDKShared0237788514164b73.DeploymentBlocked => "deployment.blocked",
                AutoSDKShared0237788514164b73.DeploymentBuildRequested => "deployment.build-requested",
                AutoSDKShared0237788514164b73.DeploymentCanceled => "deployment.canceled",
                AutoSDKShared0237788514164b73.DeploymentCheckRerequested => "deployment.check-rerequested",
                AutoSDKShared0237788514164b73.DeploymentCheckrunCancel => "deployment.checkrun.cancel",
                AutoSDKShared0237788514164b73.DeploymentCheckrunStart => "deployment.checkrun.start",
                AutoSDKShared0237788514164b73.DeploymentChecksFailed => "deployment.checks.failed",
                AutoSDKShared0237788514164b73.DeploymentChecksSucceeded => "deployment.checks.succeeded",
                AutoSDKShared0237788514164b73.DeploymentCleanup => "deployment.cleanup",
                AutoSDKShared0237788514164b73.DeploymentCreated => "deployment.created",
                AutoSDKShared0237788514164b73.DeploymentError => "deployment.error",
                AutoSDKShared0237788514164b73.DeploymentIntegrationActionCancel => "deployment.integration.action.cancel",
                AutoSDKShared0237788514164b73.DeploymentIntegrationActionCleanup => "deployment.integration.action.cleanup",
                AutoSDKShared0237788514164b73.DeploymentIntegrationActionStart => "deployment.integration.action.start",
                AutoSDKShared0237788514164b73.DeploymentPromoted => "deployment.promoted",
                AutoSDKShared0237788514164b73.DeploymentReady => "deployment.ready",
                AutoSDKShared0237788514164b73.DeploymentRollback => "deployment.rollback",
                AutoSDKShared0237788514164b73.DeploymentSucceeded => "deployment.succeeded",
                AutoSDKShared0237788514164b73.DomainCreatedHyphen => "domain-created",
                AutoSDKShared0237788514164b73.DomainAutoRenewChanged => "domain.auto-renew.changed",
                AutoSDKShared0237788514164b73.DomainCertificateAdd => "domain.certificate.add",
                AutoSDKShared0237788514164b73.DomainCertificateAddFailed => "domain.certificate.add.failed",
                AutoSDKShared0237788514164b73.DomainCertificateDeleted => "domain.certificate.deleted",
                AutoSDKShared0237788514164b73.DomainCertificateRenew => "domain.certificate.renew",
                AutoSDKShared0237788514164b73.DomainCertificateRenewFailed => "domain.certificate.renew.failed",
                AutoSDKShared0237788514164b73.DomainCreated => "domain.created",
                AutoSDKShared0237788514164b73.DomainDnsRecordsChanged => "domain.dns.records.changed",
                AutoSDKShared0237788514164b73.DomainRenewal => "domain.renewal",
                AutoSDKShared0237788514164b73.DomainRenewalFailed => "domain.renewal.failed",
                AutoSDKShared0237788514164b73.DomainTransferInCompleted => "domain.transfer-in.completed",
                AutoSDKShared0237788514164b73.DomainTransferInFailed => "domain.transfer-in.failed",
                AutoSDKShared0237788514164b73.DomainTransferInStarted => "domain.transfer-in.started",
                AutoSDKShared0237788514164b73.EdgeConfigCreated => "edge-config.created",
                AutoSDKShared0237788514164b73.EdgeConfigDeleted => "edge-config.deleted",
                AutoSDKShared0237788514164b73.EdgeConfigItemsUpdated => "edge-config.items.updated",
                AutoSDKShared0237788514164b73.FirewallAttack => "firewall.attack",
                AutoSDKShared0237788514164b73.FirewallCustomRuleAnomaly => "firewall.custom-rule-anomaly",
                AutoSDKShared0237788514164b73.FirewallSystemRuleAnomaly => "firewall.system-rule-anomaly",
                AutoSDKShared0237788514164b73.FlagCreated => "flag.created",
                AutoSDKShared0237788514164b73.FlagDeleted => "flag.deleted",
                AutoSDKShared0237788514164b73.FlagSegmentCreated => "flag.segment.created",
                AutoSDKShared0237788514164b73.FlagSegmentDeleted => "flag.segment.deleted",
                AutoSDKShared0237788514164b73.FlagSegmentUpdated => "flag.segment.updated",
                AutoSDKShared0237788514164b73.FlagUpdated => "flag.updated",
                AutoSDKShared0237788514164b73.FunctionArchivalRequired => "function.archival-required",
                AutoSDKShared0237788514164b73.FunctionRemovalRequired => "function.removal-required",
                AutoSDKShared0237788514164b73.IntegrationConfigurationPermissionUpdatedHyphen => "integration-configuration-permission-updated",
                AutoSDKShared0237788514164b73.IntegrationConfigurationRemovedHyphen => "integration-configuration-removed",
                AutoSDKShared0237788514164b73.IntegrationConfigurationScopeChangeConfirmedHyphen => "integration-configuration-scope-change-confirmed",
                AutoSDKShared0237788514164b73.IntegrationConfigurationPermissionUpgraded => "integration-configuration.permission-upgraded",
                AutoSDKShared0237788514164b73.IntegrationConfigurationRemoved => "integration-configuration.removed",
                AutoSDKShared0237788514164b73.IntegrationConfigurationScopeChangeConfirmed => "integration-configuration.scope-change-confirmed",
                AutoSDKShared0237788514164b73.IntegrationConfigurationTransferred => "integration-configuration.transferred",
                AutoSDKShared0237788514164b73.IntegrationResourceProjectConnected => "integration-resource.project-connected",
                AutoSDKShared0237788514164b73.IntegrationResourceProjectDisconnected => "integration-resource.project-disconnected",
                AutoSDKShared0237788514164b73.MarketplaceInvoiceCreated => "marketplace.invoice.created",
                AutoSDKShared0237788514164b73.MarketplaceInvoiceNotpaid => "marketplace.invoice.notpaid",
                AutoSDKShared0237788514164b73.MarketplaceInvoiceOverdue => "marketplace.invoice.overdue",
                AutoSDKShared0237788514164b73.MarketplaceInvoicePaid => "marketplace.invoice.paid",
                AutoSDKShared0237788514164b73.MarketplaceInvoiceRefunded => "marketplace.invoice.refunded",
                AutoSDKShared0237788514164b73.MarketplaceMemberChanged => "marketplace.member.changed",
                AutoSDKShared0237788514164b73.MessageCreated => "message.created",
                AutoSDKShared0237788514164b73.MessageDeleted => "message.deleted",
                AutoSDKShared0237788514164b73.MessageMentioned => "message.mentioned",
                AutoSDKShared0237788514164b73.MessageReactionAdded => "message.reaction-added",
                AutoSDKShared0237788514164b73.MessageReactionRemoved => "message.reaction-removed",
                AutoSDKShared0237788514164b73.MessageUpdated => "message.updated",
                AutoSDKShared0237788514164b73.ObservabilityAnomaly => "observability.anomaly",
                AutoSDKShared0237788514164b73.ObservabilityAnomalyError => "observability.anomaly-error",
                AutoSDKShared0237788514164b73.ObservabilityErrorAnomaly => "observability.error-anomaly",
                AutoSDKShared0237788514164b73.ObservabilityUsageAnomaly => "observability.usage-anomaly",
                AutoSDKShared0237788514164b73.PageIntegrityConnectSrcDetected => "page-integrity.connect-src.detected",
                AutoSDKShared0237788514164b73.PageIntegrityHeaderChanged => "page-integrity.header.changed",
                AutoSDKShared0237788514164b73.PageIntegrityRuntimeWarningDetected => "page-integrity.runtime-warning.detected",
                AutoSDKShared0237788514164b73.PageIntegrityScriptChanged => "page-integrity.script.changed",
                AutoSDKShared0237788514164b73.PageIntegrityScriptDetected => "page-integrity.script.detected",
                AutoSDKShared0237788514164b73.ProjectCreatedHyphen => "project-created",
                AutoSDKShared0237788514164b73.ProjectRemovedHyphen => "project-removed",
                AutoSDKShared0237788514164b73.ProjectConnectionCreated => "project.connection.created",
                AutoSDKShared0237788514164b73.ProjectConnectionDeleted => "project.connection.deleted",
                AutoSDKShared0237788514164b73.ProjectConnectionUpdated => "project.connection.updated",
                AutoSDKShared0237788514164b73.ProjectCreated => "project.created",
                AutoSDKShared0237788514164b73.ProjectDomainCreated => "project.domain.created",
                AutoSDKShared0237788514164b73.ProjectDomainDeleted => "project.domain.deleted",
                AutoSDKShared0237788514164b73.ProjectDomainMoved => "project.domain.moved",
                AutoSDKShared0237788514164b73.ProjectDomainUnverified => "project.domain.unverified",
                AutoSDKShared0237788514164b73.ProjectDomainUpdated => "project.domain.updated",
                AutoSDKShared0237788514164b73.ProjectDomainVerified => "project.domain.verified",
                AutoSDKShared0237788514164b73.ProjectEnvVariableCreated => "project.env-variable.created",
                AutoSDKShared0237788514164b73.ProjectEnvVariableDeleted => "project.env-variable.deleted",
                AutoSDKShared0237788514164b73.ProjectEnvVariableUpdated => "project.env-variable.updated",
                AutoSDKShared0237788514164b73.ProjectRemoved => "project.removed",
                AutoSDKShared0237788514164b73.ProjectRenamed => "project.renamed",
                AutoSDKShared0237788514164b73.ProjectRollingReleaseAborted => "project.rolling-release.aborted",
                AutoSDKShared0237788514164b73.ProjectRollingReleaseApproved => "project.rolling-release.approved",
                AutoSDKShared0237788514164b73.ProjectRollingReleaseCompleted => "project.rolling-release.completed",
                AutoSDKShared0237788514164b73.ProjectRollingReleaseStarted => "project.rolling-release.started",
                AutoSDKShared0237788514164b73.SandboxSessionExpiring => "sandbox.session.expiring",
                AutoSDKShared0237788514164b73.SandboxSessionStarted => "sandbox.session.started",
                AutoSDKShared0237788514164b73.SandboxSessionStopped => "sandbox.session.stopped",
                AutoSDKShared0237788514164b73.TestWebhook => "test-webhook",
                AutoSDKShared0237788514164b73.ThreadResolved => "thread.resolved",
                AutoSDKShared0237788514164b73.ThreadUnresolved => "thread.unresolved",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoSDKShared0237788514164b73? ToEnum(string value)
        {
            return value switch
            {
                "ai-gateway.auto-reload.limit-reached" => AutoSDKShared0237788514164b73.AiGatewayAutoReloadLimitReached,
                "ai-gateway.balance-depleted" => AutoSDKShared0237788514164b73.AiGatewayBalanceDepleted,
                "ai-gateway.budget.updated" => AutoSDKShared0237788514164b73.AiGatewayBudgetUpdated,
                "alert.action_triggered" => AutoSDKShared0237788514164b73.AlertActionTriggered,
                "alerts.triggered" => AutoSDKShared0237788514164b73.AlertsTriggered,
                "botid.anomaly" => AutoSDKShared0237788514164b73.BotidAnomaly,
                "budget.reached" => AutoSDKShared0237788514164b73.BudgetReached,
                "comment.created" => AutoSDKShared0237788514164b73.CommentCreated,
                "comment.deleted" => AutoSDKShared0237788514164b73.CommentDeleted,
                "comment.mentioned" => AutoSDKShared0237788514164b73.CommentMentioned,
                "comment.reaction-added" => AutoSDKShared0237788514164b73.CommentReactionAdded,
                "comment.reaction-removed" => AutoSDKShared0237788514164b73.CommentReactionRemoved,
                "comment.resolved" => AutoSDKShared0237788514164b73.CommentResolved,
                "comment.unresolved" => AutoSDKShared0237788514164b73.CommentUnresolved,
                "comment.updated" => AutoSDKShared0237788514164b73.CommentUpdated,
                "deployment" => AutoSDKShared0237788514164b73.Deployment,
                "deployment-canceled" => AutoSDKShared0237788514164b73.DeploymentCanceledHyphen,
                "deployment-check-rerequested" => AutoSDKShared0237788514164b73.DeploymentCheckRerequestedHyphen,
                "deployment-checks-completed" => AutoSDKShared0237788514164b73.DeploymentChecksCompleted,
                "deployment-error" => AutoSDKShared0237788514164b73.DeploymentErrorHyphen,
                "deployment-prepared" => AutoSDKShared0237788514164b73.DeploymentPreparedHyphen,
                "deployment-ready" => AutoSDKShared0237788514164b73.DeploymentReadyHyphen,
                "deployment.blocked" => AutoSDKShared0237788514164b73.DeploymentBlocked,
                "deployment.build-requested" => AutoSDKShared0237788514164b73.DeploymentBuildRequested,
                "deployment.canceled" => AutoSDKShared0237788514164b73.DeploymentCanceled,
                "deployment.check-rerequested" => AutoSDKShared0237788514164b73.DeploymentCheckRerequested,
                "deployment.checkrun.cancel" => AutoSDKShared0237788514164b73.DeploymentCheckrunCancel,
                "deployment.checkrun.start" => AutoSDKShared0237788514164b73.DeploymentCheckrunStart,
                "deployment.checks.failed" => AutoSDKShared0237788514164b73.DeploymentChecksFailed,
                "deployment.checks.succeeded" => AutoSDKShared0237788514164b73.DeploymentChecksSucceeded,
                "deployment.cleanup" => AutoSDKShared0237788514164b73.DeploymentCleanup,
                "deployment.created" => AutoSDKShared0237788514164b73.DeploymentCreated,
                "deployment.error" => AutoSDKShared0237788514164b73.DeploymentError,
                "deployment.integration.action.cancel" => AutoSDKShared0237788514164b73.DeploymentIntegrationActionCancel,
                "deployment.integration.action.cleanup" => AutoSDKShared0237788514164b73.DeploymentIntegrationActionCleanup,
                "deployment.integration.action.start" => AutoSDKShared0237788514164b73.DeploymentIntegrationActionStart,
                "deployment.promoted" => AutoSDKShared0237788514164b73.DeploymentPromoted,
                "deployment.ready" => AutoSDKShared0237788514164b73.DeploymentReady,
                "deployment.rollback" => AutoSDKShared0237788514164b73.DeploymentRollback,
                "deployment.succeeded" => AutoSDKShared0237788514164b73.DeploymentSucceeded,
                "domain-created" => AutoSDKShared0237788514164b73.DomainCreatedHyphen,
                "domain.auto-renew.changed" => AutoSDKShared0237788514164b73.DomainAutoRenewChanged,
                "domain.certificate.add" => AutoSDKShared0237788514164b73.DomainCertificateAdd,
                "domain.certificate.add.failed" => AutoSDKShared0237788514164b73.DomainCertificateAddFailed,
                "domain.certificate.deleted" => AutoSDKShared0237788514164b73.DomainCertificateDeleted,
                "domain.certificate.renew" => AutoSDKShared0237788514164b73.DomainCertificateRenew,
                "domain.certificate.renew.failed" => AutoSDKShared0237788514164b73.DomainCertificateRenewFailed,
                "domain.created" => AutoSDKShared0237788514164b73.DomainCreated,
                "domain.dns.records.changed" => AutoSDKShared0237788514164b73.DomainDnsRecordsChanged,
                "domain.renewal" => AutoSDKShared0237788514164b73.DomainRenewal,
                "domain.renewal.failed" => AutoSDKShared0237788514164b73.DomainRenewalFailed,
                "domain.transfer-in.completed" => AutoSDKShared0237788514164b73.DomainTransferInCompleted,
                "domain.transfer-in.failed" => AutoSDKShared0237788514164b73.DomainTransferInFailed,
                "domain.transfer-in.started" => AutoSDKShared0237788514164b73.DomainTransferInStarted,
                "edge-config.created" => AutoSDKShared0237788514164b73.EdgeConfigCreated,
                "edge-config.deleted" => AutoSDKShared0237788514164b73.EdgeConfigDeleted,
                "edge-config.items.updated" => AutoSDKShared0237788514164b73.EdgeConfigItemsUpdated,
                "firewall.attack" => AutoSDKShared0237788514164b73.FirewallAttack,
                "firewall.custom-rule-anomaly" => AutoSDKShared0237788514164b73.FirewallCustomRuleAnomaly,
                "firewall.system-rule-anomaly" => AutoSDKShared0237788514164b73.FirewallSystemRuleAnomaly,
                "flag.created" => AutoSDKShared0237788514164b73.FlagCreated,
                "flag.deleted" => AutoSDKShared0237788514164b73.FlagDeleted,
                "flag.segment.created" => AutoSDKShared0237788514164b73.FlagSegmentCreated,
                "flag.segment.deleted" => AutoSDKShared0237788514164b73.FlagSegmentDeleted,
                "flag.segment.updated" => AutoSDKShared0237788514164b73.FlagSegmentUpdated,
                "flag.updated" => AutoSDKShared0237788514164b73.FlagUpdated,
                "function.archival-required" => AutoSDKShared0237788514164b73.FunctionArchivalRequired,
                "function.removal-required" => AutoSDKShared0237788514164b73.FunctionRemovalRequired,
                "integration-configuration-permission-updated" => AutoSDKShared0237788514164b73.IntegrationConfigurationPermissionUpdatedHyphen,
                "integration-configuration-removed" => AutoSDKShared0237788514164b73.IntegrationConfigurationRemovedHyphen,
                "integration-configuration-scope-change-confirmed" => AutoSDKShared0237788514164b73.IntegrationConfigurationScopeChangeConfirmedHyphen,
                "integration-configuration.permission-upgraded" => AutoSDKShared0237788514164b73.IntegrationConfigurationPermissionUpgraded,
                "integration-configuration.removed" => AutoSDKShared0237788514164b73.IntegrationConfigurationRemoved,
                "integration-configuration.scope-change-confirmed" => AutoSDKShared0237788514164b73.IntegrationConfigurationScopeChangeConfirmed,
                "integration-configuration.transferred" => AutoSDKShared0237788514164b73.IntegrationConfigurationTransferred,
                "integration-resource.project-connected" => AutoSDKShared0237788514164b73.IntegrationResourceProjectConnected,
                "integration-resource.project-disconnected" => AutoSDKShared0237788514164b73.IntegrationResourceProjectDisconnected,
                "marketplace.invoice.created" => AutoSDKShared0237788514164b73.MarketplaceInvoiceCreated,
                "marketplace.invoice.notpaid" => AutoSDKShared0237788514164b73.MarketplaceInvoiceNotpaid,
                "marketplace.invoice.overdue" => AutoSDKShared0237788514164b73.MarketplaceInvoiceOverdue,
                "marketplace.invoice.paid" => AutoSDKShared0237788514164b73.MarketplaceInvoicePaid,
                "marketplace.invoice.refunded" => AutoSDKShared0237788514164b73.MarketplaceInvoiceRefunded,
                "marketplace.member.changed" => AutoSDKShared0237788514164b73.MarketplaceMemberChanged,
                "message.created" => AutoSDKShared0237788514164b73.MessageCreated,
                "message.deleted" => AutoSDKShared0237788514164b73.MessageDeleted,
                "message.mentioned" => AutoSDKShared0237788514164b73.MessageMentioned,
                "message.reaction-added" => AutoSDKShared0237788514164b73.MessageReactionAdded,
                "message.reaction-removed" => AutoSDKShared0237788514164b73.MessageReactionRemoved,
                "message.updated" => AutoSDKShared0237788514164b73.MessageUpdated,
                "observability.anomaly" => AutoSDKShared0237788514164b73.ObservabilityAnomaly,
                "observability.anomaly-error" => AutoSDKShared0237788514164b73.ObservabilityAnomalyError,
                "observability.error-anomaly" => AutoSDKShared0237788514164b73.ObservabilityErrorAnomaly,
                "observability.usage-anomaly" => AutoSDKShared0237788514164b73.ObservabilityUsageAnomaly,
                "page-integrity.connect-src.detected" => AutoSDKShared0237788514164b73.PageIntegrityConnectSrcDetected,
                "page-integrity.header.changed" => AutoSDKShared0237788514164b73.PageIntegrityHeaderChanged,
                "page-integrity.runtime-warning.detected" => AutoSDKShared0237788514164b73.PageIntegrityRuntimeWarningDetected,
                "page-integrity.script.changed" => AutoSDKShared0237788514164b73.PageIntegrityScriptChanged,
                "page-integrity.script.detected" => AutoSDKShared0237788514164b73.PageIntegrityScriptDetected,
                "project-created" => AutoSDKShared0237788514164b73.ProjectCreatedHyphen,
                "project-removed" => AutoSDKShared0237788514164b73.ProjectRemovedHyphen,
                "project.connection.created" => AutoSDKShared0237788514164b73.ProjectConnectionCreated,
                "project.connection.deleted" => AutoSDKShared0237788514164b73.ProjectConnectionDeleted,
                "project.connection.updated" => AutoSDKShared0237788514164b73.ProjectConnectionUpdated,
                "project.created" => AutoSDKShared0237788514164b73.ProjectCreated,
                "project.domain.created" => AutoSDKShared0237788514164b73.ProjectDomainCreated,
                "project.domain.deleted" => AutoSDKShared0237788514164b73.ProjectDomainDeleted,
                "project.domain.moved" => AutoSDKShared0237788514164b73.ProjectDomainMoved,
                "project.domain.unverified" => AutoSDKShared0237788514164b73.ProjectDomainUnverified,
                "project.domain.updated" => AutoSDKShared0237788514164b73.ProjectDomainUpdated,
                "project.domain.verified" => AutoSDKShared0237788514164b73.ProjectDomainVerified,
                "project.env-variable.created" => AutoSDKShared0237788514164b73.ProjectEnvVariableCreated,
                "project.env-variable.deleted" => AutoSDKShared0237788514164b73.ProjectEnvVariableDeleted,
                "project.env-variable.updated" => AutoSDKShared0237788514164b73.ProjectEnvVariableUpdated,
                "project.removed" => AutoSDKShared0237788514164b73.ProjectRemoved,
                "project.renamed" => AutoSDKShared0237788514164b73.ProjectRenamed,
                "project.rolling-release.aborted" => AutoSDKShared0237788514164b73.ProjectRollingReleaseAborted,
                "project.rolling-release.approved" => AutoSDKShared0237788514164b73.ProjectRollingReleaseApproved,
                "project.rolling-release.completed" => AutoSDKShared0237788514164b73.ProjectRollingReleaseCompleted,
                "project.rolling-release.started" => AutoSDKShared0237788514164b73.ProjectRollingReleaseStarted,
                "sandbox.session.expiring" => AutoSDKShared0237788514164b73.SandboxSessionExpiring,
                "sandbox.session.started" => AutoSDKShared0237788514164b73.SandboxSessionStarted,
                "sandbox.session.stopped" => AutoSDKShared0237788514164b73.SandboxSessionStopped,
                "test-webhook" => AutoSDKShared0237788514164b73.TestWebhook,
                "thread.resolved" => AutoSDKShared0237788514164b73.ThreadResolved,
                "thread.unresolved" => AutoSDKShared0237788514164b73.ThreadUnresolved,
                _ => null,
            };
        }
    }
}