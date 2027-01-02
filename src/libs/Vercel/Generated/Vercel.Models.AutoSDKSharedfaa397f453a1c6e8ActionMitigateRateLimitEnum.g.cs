
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AutoSDKSharedfaa397f453a1c6e8ActionMitigateRateLimitEnum
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("algo")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.AutoSDKSharedfaa397f453a1c6e8ActionMitigateRateLimitEnumAlgoJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vercel.AutoSDKSharedfaa397f453a1c6e8ActionMitigateRateLimitEnumAlgo Algo { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("window")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double Window { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("limit")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double Limit { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("keys")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> Keys { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("action")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.AnyOfJsonConverter<global::Vercel.AutoSDKSharedfaa397f453a1c6e8ActionMitigateRateLimitEnumActionVariant1?, global::Vercel.AutoSDKSharedfaa397f453a1c6e8ActionMitigateRateLimitEnumActionVariant2?>))]
        public global::Vercel.AnyOf<global::Vercel.AutoSDKSharedfaa397f453a1c6e8ActionMitigateRateLimitEnumActionVariant1?, global::Vercel.AutoSDKSharedfaa397f453a1c6e8ActionMitigateRateLimitEnumActionVariant2?>? Action { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoSDKSharedfaa397f453a1c6e8ActionMitigateRateLimitEnum" /> class.
        /// </summary>
        /// <param name="algo"></param>
        /// <param name="window"></param>
        /// <param name="limit"></param>
        /// <param name="keys"></param>
        /// <param name="action"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AutoSDKSharedfaa397f453a1c6e8ActionMitigateRateLimitEnum(
            global::Vercel.AutoSDKSharedfaa397f453a1c6e8ActionMitigateRateLimitEnumAlgo algo,
            double window,
            double limit,
            global::System.Collections.Generic.IList<string> keys,
            global::Vercel.AnyOf<global::Vercel.AutoSDKSharedfaa397f453a1c6e8ActionMitigateRateLimitEnumActionVariant1?, global::Vercel.AutoSDKSharedfaa397f453a1c6e8ActionMitigateRateLimitEnumActionVariant2?>? action)
        {
            this.Algo = algo;
            this.Window = window;
            this.Limit = limit;
            this.Keys = keys ?? throw new global::System.ArgumentNullException(nameof(keys));
            this.Action = action;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoSDKSharedfaa397f453a1c6e8ActionMitigateRateLimitEnum" /> class.
        /// </summary>
        public AutoSDKSharedfaa397f453a1c6e8ActionMitigateRateLimitEnum()
        {
        }

    }
}