
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AutoSDKShared1a7462ddf91cc5e8Variant2AuthVariant1
    {
        /// <summary>
        /// Defaults to `https://vercel.com/&lt;ownerSlug&gt;` at delivery time.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("audience")]
        public string? Audience { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("mode")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.AutoSDKShared1a7462ddf91cc5e8Variant2AuthVariant1ModeJsonConverter))]
        public global::Vercel.AutoSDKShared1a7462ddf91cc5e8Variant2AuthVariant1Mode Mode { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.AutoSDKShared1a7462ddf91cc5e8Variant2AuthVariant1TypeJsonConverter))]
        public global::Vercel.AutoSDKShared1a7462ddf91cc5e8Variant2AuthVariant1Type Type { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoSDKShared1a7462ddf91cc5e8Variant2AuthVariant1" /> class.
        /// </summary>
        /// <param name="audience">
        /// Defaults to `https://vercel.com/&lt;ownerSlug&gt;` at delivery time.
        /// </param>
        /// <param name="mode"></param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AutoSDKShared1a7462ddf91cc5e8Variant2AuthVariant1(
            string? audience,
            global::Vercel.AutoSDKShared1a7462ddf91cc5e8Variant2AuthVariant1Mode mode,
            global::Vercel.AutoSDKShared1a7462ddf91cc5e8Variant2AuthVariant1Type type)
        {
            this.Audience = audience;
            this.Mode = mode;
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoSDKShared1a7462ddf91cc5e8Variant2AuthVariant1" /> class.
        /// </summary>
        public AutoSDKShared1a7462ddf91cc5e8Variant2AuthVariant1()
        {
        }

    }
}