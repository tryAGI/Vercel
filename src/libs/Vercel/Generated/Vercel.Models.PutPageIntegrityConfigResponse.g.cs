
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class PutPageIntegrityConfigResponse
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
        [global::System.Text.Json.Serialization.JsonPropertyName("computedScriptSrc")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string ComputedScriptSrc { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("connectSrcNormalizationRules")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vercel.PutPageIntegrityConfigResponseConnectSrcNormalizationRules ConnectSrcNormalizationRules { get; set; }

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
        public required global::System.Collections.Generic.IList<global::Vercel.PutPageIntegrityConfigResponseEnabledForPath> EnabledForPaths { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("enforcementScope")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.PutPageIntegrityConfigResponseEnforcementScopeJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vercel.PutPageIntegrityConfigResponseEnforcementScope EnforcementScope { get; set; }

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
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.PutPageIntegrityConfigResponseModeJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vercel.PutPageIntegrityConfigResponseMode Mode { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("newResourceBlockingPolicy")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.PutPageIntegrityConfigResponseNewResourceBlockingPolicyJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vercel.PutPageIntegrityConfigResponseNewResourceBlockingPolicy NewResourceBlockingPolicy { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("notifications")]
        public object? Notifications { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("omitScriptNonce")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool OmitScriptNonce { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("scriptApprovalRules")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vercel.PutPageIntegrityConfigResponseScriptApprovalRules ScriptApprovalRules { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("updatedAt")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double UpdatedAt { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("updatedBy")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string UpdatedBy { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("updater")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vercel.PutPageIntegrityConfigResponseUpdater Updater { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PutPageIntegrityConfigResponse" /> class.
        /// </summary>
        /// <param name="allowUnsafeScriptSrcKeywords"></param>
        /// <param name="computedScriptSrc"></param>
        /// <param name="connectSrcNormalizationRules"></param>
        /// <param name="enabled"></param>
        /// <param name="enabledForPaths"></param>
        /// <param name="enforcementScope"></param>
        /// <param name="enforcePercentage"></param>
        /// <param name="mode"></param>
        /// <param name="newResourceBlockingPolicy"></param>
        /// <param name="omitScriptNonce"></param>
        /// <param name="scriptApprovalRules"></param>
        /// <param name="updatedAt"></param>
        /// <param name="updatedBy"></param>
        /// <param name="updater"></param>
        /// <param name="compiledPathRegexes"></param>
        /// <param name="notifications"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PutPageIntegrityConfigResponse(
            bool allowUnsafeScriptSrcKeywords,
            string computedScriptSrc,
            global::Vercel.PutPageIntegrityConfigResponseConnectSrcNormalizationRules connectSrcNormalizationRules,
            bool enabled,
            global::System.Collections.Generic.IList<global::Vercel.PutPageIntegrityConfigResponseEnabledForPath> enabledForPaths,
            global::Vercel.PutPageIntegrityConfigResponseEnforcementScope enforcementScope,
            double enforcePercentage,
            global::Vercel.PutPageIntegrityConfigResponseMode mode,
            global::Vercel.PutPageIntegrityConfigResponseNewResourceBlockingPolicy newResourceBlockingPolicy,
            bool omitScriptNonce,
            global::Vercel.PutPageIntegrityConfigResponseScriptApprovalRules scriptApprovalRules,
            double updatedAt,
            string updatedBy,
            global::Vercel.PutPageIntegrityConfigResponseUpdater updater,
            global::System.Collections.Generic.IList<string>? compiledPathRegexes,
            object? notifications)
        {
            this.AllowUnsafeScriptSrcKeywords = allowUnsafeScriptSrcKeywords;
            this.CompiledPathRegexes = compiledPathRegexes;
            this.ComputedScriptSrc = computedScriptSrc ?? throw new global::System.ArgumentNullException(nameof(computedScriptSrc));
            this.ConnectSrcNormalizationRules = connectSrcNormalizationRules ?? throw new global::System.ArgumentNullException(nameof(connectSrcNormalizationRules));
            this.Enabled = enabled;
            this.EnabledForPaths = enabledForPaths ?? throw new global::System.ArgumentNullException(nameof(enabledForPaths));
            this.EnforcementScope = enforcementScope;
            this.EnforcePercentage = enforcePercentage;
            this.Mode = mode;
            this.NewResourceBlockingPolicy = newResourceBlockingPolicy;
            this.Notifications = notifications;
            this.OmitScriptNonce = omitScriptNonce;
            this.ScriptApprovalRules = scriptApprovalRules ?? throw new global::System.ArgumentNullException(nameof(scriptApprovalRules));
            this.UpdatedAt = updatedAt;
            this.UpdatedBy = updatedBy ?? throw new global::System.ArgumentNullException(nameof(updatedBy));
            this.Updater = updater ?? throw new global::System.ArgumentNullException(nameof(updater));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PutPageIntegrityConfigResponse" /> class.
        /// </summary>
        public PutPageIntegrityConfigResponse()
        {
        }

    }
}