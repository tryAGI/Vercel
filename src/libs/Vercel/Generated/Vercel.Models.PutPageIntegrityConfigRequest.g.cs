
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class PutPageIntegrityConfigRequest
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("enabled")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool Enabled { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("mode")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.PutPageIntegrityConfigRequestModeJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vercel.PutPageIntegrityConfigRequestMode Mode { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("enforcementScope")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.PutPageIntegrityConfigRequestEnforcementScopeJsonConverter))]
        public global::Vercel.PutPageIntegrityConfigRequestEnforcementScope? EnforcementScope { get; set; }

        /// <summary>
        /// Default Value: 0
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("enforcePercentage")]
        public int? EnforcePercentage { get; set; }

        /// <summary>
        /// Default Value: allow
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("newResourceBlockingPolicy")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.PutPageIntegrityConfigRequestNewResourceBlockingPolicyJsonConverter))]
        public global::Vercel.PutPageIntegrityConfigRequestNewResourceBlockingPolicy? NewResourceBlockingPolicy { get; set; }

        /// <summary>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("allowUnsafeScriptSrcKeywords")]
        public bool? AllowUnsafeScriptSrcKeywords { get; set; }

        /// <summary>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("omitScriptNonce")]
        public bool? OmitScriptNonce { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("enabledForPaths")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Vercel.PutPageIntegrityConfigRequestEnabledForPath> EnabledForPaths { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("notifications")]
        public global::Vercel.PutPageIntegrityConfigRequestNotifications? Notifications { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("connectSrcNormalizationRules")]
        public global::Vercel.PutPageIntegrityConfigRequestConnectSrcNormalizationRules? ConnectSrcNormalizationRules { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("scriptApprovalRules")]
        public global::Vercel.PutPageIntegrityConfigRequestScriptApprovalRules? ScriptApprovalRules { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PutPageIntegrityConfigRequest" /> class.
        /// </summary>
        /// <param name="enabled"></param>
        /// <param name="mode"></param>
        /// <param name="enabledForPaths"></param>
        /// <param name="enforcementScope"></param>
        /// <param name="enforcePercentage">
        /// Default Value: 0
        /// </param>
        /// <param name="newResourceBlockingPolicy">
        /// Default Value: allow
        /// </param>
        /// <param name="allowUnsafeScriptSrcKeywords">
        /// Default Value: false
        /// </param>
        /// <param name="omitScriptNonce">
        /// Default Value: false
        /// </param>
        /// <param name="notifications"></param>
        /// <param name="connectSrcNormalizationRules"></param>
        /// <param name="scriptApprovalRules"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PutPageIntegrityConfigRequest(
            bool enabled,
            global::Vercel.PutPageIntegrityConfigRequestMode mode,
            global::System.Collections.Generic.IList<global::Vercel.PutPageIntegrityConfigRequestEnabledForPath> enabledForPaths,
            global::Vercel.PutPageIntegrityConfigRequestEnforcementScope? enforcementScope,
            int? enforcePercentage,
            global::Vercel.PutPageIntegrityConfigRequestNewResourceBlockingPolicy? newResourceBlockingPolicy,
            bool? allowUnsafeScriptSrcKeywords,
            bool? omitScriptNonce,
            global::Vercel.PutPageIntegrityConfigRequestNotifications? notifications,
            global::Vercel.PutPageIntegrityConfigRequestConnectSrcNormalizationRules? connectSrcNormalizationRules,
            global::Vercel.PutPageIntegrityConfigRequestScriptApprovalRules? scriptApprovalRules)
        {
            this.Enabled = enabled;
            this.Mode = mode;
            this.EnforcementScope = enforcementScope;
            this.EnforcePercentage = enforcePercentage;
            this.NewResourceBlockingPolicy = newResourceBlockingPolicy;
            this.AllowUnsafeScriptSrcKeywords = allowUnsafeScriptSrcKeywords;
            this.OmitScriptNonce = omitScriptNonce;
            this.EnabledForPaths = enabledForPaths ?? throw new global::System.ArgumentNullException(nameof(enabledForPaths));
            this.Notifications = notifications;
            this.ConnectSrcNormalizationRules = connectSrcNormalizationRules;
            this.ScriptApprovalRules = scriptApprovalRules;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PutPageIntegrityConfigRequest" /> class.
        /// </summary>
        public PutPageIntegrityConfigRequest()
        {
        }

    }
}