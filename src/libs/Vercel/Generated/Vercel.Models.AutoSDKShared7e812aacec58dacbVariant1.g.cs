
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AutoSDKShared7e812aacec58dacbVariant1
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("auth")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.OneOfJsonConverter<global::Vercel.AutoSDKShared7e812aacec58dacbVariant1AuthVariant1, global::Vercel.AutoSDKShared7e812aacec58dacbVariant1AuthVariant2>))]
        public global::Vercel.OneOf<global::Vercel.AutoSDKShared7e812aacec58dacbVariant1AuthVariant1, global::Vercel.AutoSDKShared7e812aacec58dacbVariant1AuthVariant2>? Auth { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("compression")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.AutoSDKShared7e812aacec58dacbVariant1CompressionJsonConverter))]
        public global::Vercel.AutoSDKShared7e812aacec58dacbVariant1Compression? Compression { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("encoding")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.AutoSDKShared7e812aacec58dacbVariant1EncodingJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vercel.AutoSDKShared7e812aacec58dacbVariant1Encoding Encoding { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("endpoint")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Endpoint { get; set; }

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
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.OneOfJsonConverter<string, global::Vercel.AutoSDKShared7e812aacec58dacbVariant1Secret>))]
        public global::Vercel.OneOf<string, global::Vercel.AutoSDKShared7e812aacec58dacbVariant1Secret>? Secret { get; set; }

        /// <summary>
        /// Whether the drain's deliveries egress from Vercel's static IPs for the drain's region instead of shared egress, so the destination can allowlist them. The static IPs are shared across Vercel customers, so the destination must still verify the drain's signature or OIDC token. Only `http` and `otlphttp` deliveries support it. Defaults to `false`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("staticIp")]
        public bool? StaticIp { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.AutoSDKShared7e812aacec58dacbVariant1TypeJsonConverter))]
        public global::Vercel.AutoSDKShared7e812aacec58dacbVariant1Type Type { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoSDKShared7e812aacec58dacbVariant1" /> class.
        /// </summary>
        /// <param name="encoding"></param>
        /// <param name="endpoint"></param>
        /// <param name="headers"></param>
        /// <param name="auth"></param>
        /// <param name="compression"></param>
        /// <param name="secret"></param>
        /// <param name="staticIp">
        /// Whether the drain's deliveries egress from Vercel's static IPs for the drain's region instead of shared egress, so the destination can allowlist them. The static IPs are shared across Vercel customers, so the destination must still verify the drain's signature or OIDC token. Only `http` and `otlphttp` deliveries support it. Defaults to `false`.
        /// </param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AutoSDKShared7e812aacec58dacbVariant1(
            global::Vercel.AutoSDKShared7e812aacec58dacbVariant1Encoding encoding,
            string endpoint,
            global::System.Collections.Generic.Dictionary<string, string> headers,
            global::Vercel.OneOf<global::Vercel.AutoSDKShared7e812aacec58dacbVariant1AuthVariant1, global::Vercel.AutoSDKShared7e812aacec58dacbVariant1AuthVariant2>? auth,
            global::Vercel.AutoSDKShared7e812aacec58dacbVariant1Compression? compression,
            global::Vercel.OneOf<string, global::Vercel.AutoSDKShared7e812aacec58dacbVariant1Secret>? secret,
            bool? staticIp,
            global::Vercel.AutoSDKShared7e812aacec58dacbVariant1Type type)
        {
            this.Auth = auth;
            this.Compression = compression;
            this.Encoding = encoding;
            this.Endpoint = endpoint ?? throw new global::System.ArgumentNullException(nameof(endpoint));
            this.Headers = headers ?? throw new global::System.ArgumentNullException(nameof(headers));
            this.Secret = secret;
            this.StaticIp = staticIp;
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoSDKShared7e812aacec58dacbVariant1" /> class.
        /// </summary>
        public AutoSDKShared7e812aacec58dacbVariant1()
        {
        }

    }
}