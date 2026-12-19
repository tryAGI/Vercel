
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AutoSDKSharedfaa397f453a1c6e8ActionMitigate
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("action")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.AutoSDKSharedfaa397f453a1c6e8ActionMitigateActionJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vercel.AutoSDKSharedfaa397f453a1c6e8ActionMitigateAction Action { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("rateLimit")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.AnyOfJsonConverter<global::Vercel.AutoSDKSharedfaa397f453a1c6e8ActionMitigateRateLimitEnum, global::Vercel.AutoSDKSharedfaa397f453a1c6e8ActionMitigateRateLimitEnum2?>))]
        public global::Vercel.AnyOf<global::Vercel.AutoSDKSharedfaa397f453a1c6e8ActionMitigateRateLimitEnum, global::Vercel.AutoSDKSharedfaa397f453a1c6e8ActionMitigateRateLimitEnum2?>? RateLimit { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("redirect")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.AnyOfJsonConverter<global::Vercel.AutoSDKSharedfaa397f453a1c6e8ActionMitigateRedirectEnum, global::Vercel.AutoSDKSharedfaa397f453a1c6e8ActionMitigateRedirectEnum2?>))]
        public global::Vercel.AnyOf<global::Vercel.AutoSDKSharedfaa397f453a1c6e8ActionMitigateRedirectEnum, global::Vercel.AutoSDKSharedfaa397f453a1c6e8ActionMitigateRedirectEnum2?>? Redirect { get; set; }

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
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.OneOfJsonConverter<global::Vercel.AutoSDKSharedfaa397f453a1c6e8ActionMitigateLogHeaders?, global::System.Collections.Generic.IList<string>>))]
        public global::Vercel.OneOf<global::Vercel.AutoSDKSharedfaa397f453a1c6e8ActionMitigateLogHeaders?, global::System.Collections.Generic.IList<string>>? LogHeaders { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoSDKSharedfaa397f453a1c6e8ActionMitigate" /> class.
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
        public AutoSDKSharedfaa397f453a1c6e8ActionMitigate(
            global::Vercel.AutoSDKSharedfaa397f453a1c6e8ActionMitigateAction action,
            global::Vercel.AnyOf<global::Vercel.AutoSDKSharedfaa397f453a1c6e8ActionMitigateRateLimitEnum, global::Vercel.AutoSDKSharedfaa397f453a1c6e8ActionMitigateRateLimitEnum2?>? rateLimit,
            global::Vercel.AnyOf<global::Vercel.AutoSDKSharedfaa397f453a1c6e8ActionMitigateRedirectEnum, global::Vercel.AutoSDKSharedfaa397f453a1c6e8ActionMitigateRedirectEnum2?>? redirect,
            string? actionDuration,
            bool? bypassSystem,
            global::Vercel.OneOf<global::Vercel.AutoSDKSharedfaa397f453a1c6e8ActionMitigateLogHeaders?, global::System.Collections.Generic.IList<string>>? logHeaders)
        {
            this.Action = action;
            this.RateLimit = rateLimit;
            this.Redirect = redirect;
            this.ActionDuration = actionDuration;
            this.BypassSystem = bypassSystem;
            this.LogHeaders = logHeaders;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoSDKSharedfaa397f453a1c6e8ActionMitigate" /> class.
        /// </summary>
        public AutoSDKSharedfaa397f453a1c6e8ActionMitigate()
        {
        }

    }
}