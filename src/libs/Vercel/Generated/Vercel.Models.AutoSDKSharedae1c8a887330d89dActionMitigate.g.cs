
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AutoSDKSharedae1c8a887330d89dActionMitigate
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("action")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.AutoSDKSharedae1c8a887330d89dActionMitigateActionJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vercel.AutoSDKSharedae1c8a887330d89dActionMitigateAction Action { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("rateLimit")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.AnyOfJsonConverter<global::Vercel.AutoSDKSharedae1c8a887330d89dActionMitigateRateLimitEnum, global::Vercel.AutoSDKSharedae1c8a887330d89dActionMitigateRateLimitEnum2?>))]
        public global::Vercel.AnyOf<global::Vercel.AutoSDKSharedae1c8a887330d89dActionMitigateRateLimitEnum, global::Vercel.AutoSDKSharedae1c8a887330d89dActionMitigateRateLimitEnum2?>? RateLimit { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("redirect")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.AnyOfJsonConverter<global::Vercel.AutoSDKSharedae1c8a887330d89dActionMitigateRedirectEnum, global::Vercel.AutoSDKSharedae1c8a887330d89dActionMitigateRedirectEnum2?>))]
        public global::Vercel.AnyOf<global::Vercel.AutoSDKSharedae1c8a887330d89dActionMitigateRedirectEnum, global::Vercel.AutoSDKSharedae1c8a887330d89dActionMitigateRedirectEnum2?>? Redirect { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("actionDuration")]
        public string? ActionDuration { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("bypassSystem")]
        public bool? BypassSystem { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("logHeaders")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.OneOfJsonConverter<global::Vercel.AutoSDKSharedae1c8a887330d89dActionMitigateLogHeaders?, global::System.Collections.Generic.IList<string>>))]
        public global::Vercel.OneOf<global::Vercel.AutoSDKSharedae1c8a887330d89dActionMitigateLogHeaders?, global::System.Collections.Generic.IList<string>>? LogHeaders { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoSDKSharedae1c8a887330d89dActionMitigate" /> class.
        /// </summary>
        /// <param name="action"></param>
        /// <param name="rateLimit"></param>
        /// <param name="redirect"></param>
        /// <param name="actionDuration"></param>
        /// <param name="bypassSystem"></param>
        /// <param name="logHeaders"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AutoSDKSharedae1c8a887330d89dActionMitigate(
            global::Vercel.AutoSDKSharedae1c8a887330d89dActionMitigateAction action,
            global::Vercel.AnyOf<global::Vercel.AutoSDKSharedae1c8a887330d89dActionMitigateRateLimitEnum, global::Vercel.AutoSDKSharedae1c8a887330d89dActionMitigateRateLimitEnum2?>? rateLimit,
            global::Vercel.AnyOf<global::Vercel.AutoSDKSharedae1c8a887330d89dActionMitigateRedirectEnum, global::Vercel.AutoSDKSharedae1c8a887330d89dActionMitigateRedirectEnum2?>? redirect,
            string? actionDuration,
            bool? bypassSystem,
            global::Vercel.OneOf<global::Vercel.AutoSDKSharedae1c8a887330d89dActionMitigateLogHeaders?, global::System.Collections.Generic.IList<string>>? logHeaders)
        {
            this.Action = action;
            this.RateLimit = rateLimit;
            this.Redirect = redirect;
            this.ActionDuration = actionDuration;
            this.BypassSystem = bypassSystem;
            this.LogHeaders = logHeaders;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoSDKSharedae1c8a887330d89dActionMitigate" /> class.
        /// </summary>
        public AutoSDKSharedae1c8a887330d89dActionMitigate()
        {
        }

    }
}