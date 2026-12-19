
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class GetPageIntegrityConfigResponse
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("allowUnsafeScriptSrcKeywords")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool AllowUnsafeScriptSrcKeywords { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("compiledPathRegexes")]
        public global::System.Collections.Generic.IList<string>? CompiledPathRegexes { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("computedConnectSrc")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string ComputedConnectSrc { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("computedScriptSrc")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string ComputedScriptSrc { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("connectSrcNormalizationRules")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vercel.GetPageIntegrityConfigResponseConnectSrcNormalizationRules ConnectSrcNormalizationRules { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("enabled")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool Enabled { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("enabledForPaths")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Vercel.GetPageIntegrityConfigResponseEnabledForPath> EnabledForPaths { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("enforcementScope")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.GetPageIntegrityConfigResponseEnforcementScopeJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vercel.GetPageIntegrityConfigResponseEnforcementScope EnforcementScope { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("enforcementWarnings")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Vercel.GetPageIntegrityConfigResponseEnforcementWarning> EnforcementWarnings { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("enforcePercentage")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double EnforcePercentage { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("mode")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.GetPageIntegrityConfigResponseModeJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vercel.GetPageIntegrityConfigResponseMode Mode { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("newResourceBlockingPolicy")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.GetPageIntegrityConfigResponseNewResourceBlockingPolicyJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vercel.GetPageIntegrityConfigResponseNewResourceBlockingPolicy NewResourceBlockingPolicy { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("notifications")]
        public global::Vercel.GetPageIntegrityConfigResponseNotifications? Notifications { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("omitScriptNonce")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool OmitScriptNonce { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("runtimeFindings")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Vercel.GetPageIntegrityConfigResponseRuntimeFinding> RuntimeFindings { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("scriptApprovalRules")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vercel.GetPageIntegrityConfigResponseScriptApprovalRules ScriptApprovalRules { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("updatedAt")]
        public double? UpdatedAt { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("updatedBy")]
        public string? UpdatedBy { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("updater")]
        public global::Vercel.GetPageIntegrityConfigResponseUpdater? Updater { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetPageIntegrityConfigResponse" /> class.
        /// </summary>
        /// <param name="allowUnsafeScriptSrcKeywords"></param>
        /// <param name="computedConnectSrc"></param>
        /// <param name="computedScriptSrc"></param>
        /// <param name="connectSrcNormalizationRules"></param>
        /// <param name="enabled"></param>
        /// <param name="enabledForPaths"></param>
        /// <param name="enforcementScope"></param>
        /// <param name="enforcementWarnings"></param>
        /// <param name="enforcePercentage"></param>
        /// <param name="mode"></param>
        /// <param name="newResourceBlockingPolicy"></param>
        /// <param name="omitScriptNonce"></param>
        /// <param name="runtimeFindings"></param>
        /// <param name="scriptApprovalRules"></param>
        /// <param name="compiledPathRegexes"></param>
        /// <param name="notifications"></param>
        /// <param name="updatedAt"></param>
        /// <param name="updatedBy"></param>
        /// <param name="updater"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetPageIntegrityConfigResponse(
            bool allowUnsafeScriptSrcKeywords,
            string computedConnectSrc,
            string computedScriptSrc,
            global::Vercel.GetPageIntegrityConfigResponseConnectSrcNormalizationRules connectSrcNormalizationRules,
            bool enabled,
            global::System.Collections.Generic.IList<global::Vercel.GetPageIntegrityConfigResponseEnabledForPath> enabledForPaths,
            global::Vercel.GetPageIntegrityConfigResponseEnforcementScope enforcementScope,
            global::System.Collections.Generic.IList<global::Vercel.GetPageIntegrityConfigResponseEnforcementWarning> enforcementWarnings,
            double enforcePercentage,
            global::Vercel.GetPageIntegrityConfigResponseMode mode,
            global::Vercel.GetPageIntegrityConfigResponseNewResourceBlockingPolicy newResourceBlockingPolicy,
            bool omitScriptNonce,
            global::System.Collections.Generic.IList<global::Vercel.GetPageIntegrityConfigResponseRuntimeFinding> runtimeFindings,
            global::Vercel.GetPageIntegrityConfigResponseScriptApprovalRules scriptApprovalRules,
            global::System.Collections.Generic.IList<string>? compiledPathRegexes,
            global::Vercel.GetPageIntegrityConfigResponseNotifications? notifications,
            double? updatedAt,
            string? updatedBy,
            global::Vercel.GetPageIntegrityConfigResponseUpdater? updater)
        {
            this.AllowUnsafeScriptSrcKeywords = allowUnsafeScriptSrcKeywords;
            this.CompiledPathRegexes = compiledPathRegexes;
            this.ComputedConnectSrc = computedConnectSrc ?? throw new global::System.ArgumentNullException(nameof(computedConnectSrc));
            this.ComputedScriptSrc = computedScriptSrc ?? throw new global::System.ArgumentNullException(nameof(computedScriptSrc));
            this.ConnectSrcNormalizationRules = connectSrcNormalizationRules ?? throw new global::System.ArgumentNullException(nameof(connectSrcNormalizationRules));
            this.Enabled = enabled;
            this.EnabledForPaths = enabledForPaths ?? throw new global::System.ArgumentNullException(nameof(enabledForPaths));
            this.EnforcementScope = enforcementScope;
            this.EnforcementWarnings = enforcementWarnings ?? throw new global::System.ArgumentNullException(nameof(enforcementWarnings));
            this.EnforcePercentage = enforcePercentage;
            this.Mode = mode;
            this.NewResourceBlockingPolicy = newResourceBlockingPolicy;
            this.Notifications = notifications;
            this.OmitScriptNonce = omitScriptNonce;
            this.RuntimeFindings = runtimeFindings ?? throw new global::System.ArgumentNullException(nameof(runtimeFindings));
            this.ScriptApprovalRules = scriptApprovalRules ?? throw new global::System.ArgumentNullException(nameof(scriptApprovalRules));
            this.UpdatedAt = updatedAt;
            this.UpdatedBy = updatedBy;
            this.Updater = updater;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetPageIntegrityConfigResponse" /> class.
        /// </summary>
        public GetPageIntegrityConfigResponse()
        {
        }

    }
}