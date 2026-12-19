
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AutoSDKShared7e812aacec58dacbVariant2
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("auth")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.OneOfJsonConverter<global::Vercel.AutoSDKShared7e812aacec58dacbVariant2AuthVariant1, global::Vercel.AutoSDKShared7e812aacec58dacbVariant2AuthVariant2>))]
        public global::Vercel.OneOf<global::Vercel.AutoSDKShared7e812aacec58dacbVariant2AuthVariant1, global::Vercel.AutoSDKShared7e812aacec58dacbVariant2AuthVariant2>? Auth { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("encoding")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.AutoSDKShared7e812aacec58dacbVariant2EncodingJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vercel.AutoSDKShared7e812aacec58dacbVariant2Encoding Encoding { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("endpoint")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vercel.AutoSDKShared7e812aacec58dacbVariant2Endpoint Endpoint { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("headers")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.Dictionary<string, string> Headers { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("secret")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.OneOfJsonConverter<string, global::Vercel.AutoSDKShared7e812aacec58dacbVariant2Secret>))]
        public global::Vercel.OneOf<string, global::Vercel.AutoSDKShared7e812aacec58dacbVariant2Secret>? Secret { get; set; }

        /// <summary>
        /// See {@link DrainDeliveryHttp.staticIp}.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("staticIp")]
        public bool? StaticIp { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.AutoSDKShared7e812aacec58dacbVariant2TypeJsonConverter))]
        public global::Vercel.AutoSDKShared7e812aacec58dacbVariant2Type Type { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoSDKShared7e812aacec58dacbVariant2" /> class.
        /// </summary>
        /// <param name="encoding"></param>
        /// <param name="endpoint"></param>
        /// <param name="headers"></param>
        /// <param name="auth"></param>
        /// <param name="secret"></param>
        /// <param name="staticIp">
        /// See {@link DrainDeliveryHttp.staticIp}.
        /// </param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AutoSDKShared7e812aacec58dacbVariant2(
            global::Vercel.AutoSDKShared7e812aacec58dacbVariant2Encoding encoding,
            global::Vercel.AutoSDKShared7e812aacec58dacbVariant2Endpoint endpoint,
            global::System.Collections.Generic.Dictionary<string, string> headers,
            global::Vercel.OneOf<global::Vercel.AutoSDKShared7e812aacec58dacbVariant2AuthVariant1, global::Vercel.AutoSDKShared7e812aacec58dacbVariant2AuthVariant2>? auth,
            global::Vercel.OneOf<string, global::Vercel.AutoSDKShared7e812aacec58dacbVariant2Secret>? secret,
            bool? staticIp,
            global::Vercel.AutoSDKShared7e812aacec58dacbVariant2Type type)
        {
            this.Auth = auth;
            this.Encoding = encoding;
            this.Endpoint = endpoint ?? throw new global::System.ArgumentNullException(nameof(endpoint));
            this.Headers = headers ?? throw new global::System.ArgumentNullException(nameof(headers));
            this.Secret = secret;
            this.StaticIp = staticIp;
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoSDKShared7e812aacec58dacbVariant2" /> class.
        /// </summary>
        public AutoSDKShared7e812aacec58dacbVariant2()
        {
        }

    }
}