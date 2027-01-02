
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AutoSDKSharedbcd2cac592a87bb7Variant1
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Type { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("endpoint")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Endpoint { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("compression")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.AutoSDKSharedbcd2cac592a87bb7Variant1CompressionJsonConverter))]
        public global::Vercel.AutoSDKSharedbcd2cac592a87bb7Variant1Compression? Compression { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("encoding")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.AutoSDKSharedbcd2cac592a87bb7Variant1EncodingJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vercel.AutoSDKSharedbcd2cac592a87bb7Variant1Encoding Encoding { get; set; }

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
        public string? Secret { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("auth")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.OneOfJsonConverter<global::Vercel.AutoSDKSharedbcd2cac592a87bb7Variant1AuthVariant1, global::Vercel.AutoSDKSharedbcd2cac592a87bb7Variant1AuthVariant2>))]
        public global::Vercel.OneOf<global::Vercel.AutoSDKSharedbcd2cac592a87bb7Variant1AuthVariant1, global::Vercel.AutoSDKSharedbcd2cac592a87bb7Variant1AuthVariant2>? Auth { get; set; }

        /// <summary>
        /// Whether the drain's deliveries egress from Vercel's static IPs for the drain's region instead of shared egress, so the destination can allowlist them. The static IPs are shared across Vercel customers, so the destination must still verify the drain's signature or OIDC token. Only supported for `http` and `otlphttp` deliveries. Defaults to `false`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("staticIp")]
        public bool? StaticIp { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoSDKSharedbcd2cac592a87bb7Variant1" /> class.
        /// </summary>
        /// <param name="type"></param>
        /// <param name="endpoint"></param>
        /// <param name="encoding"></param>
        /// <param name="headers"></param>
        /// <param name="compression"></param>
        /// <param name="secret"></param>
        /// <param name="auth"></param>
        /// <param name="staticIp">
        /// Whether the drain's deliveries egress from Vercel's static IPs for the drain's region instead of shared egress, so the destination can allowlist them. The static IPs are shared across Vercel customers, so the destination must still verify the drain's signature or OIDC token. Only supported for `http` and `otlphttp` deliveries. Defaults to `false`.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AutoSDKSharedbcd2cac592a87bb7Variant1(
            string type,
            string endpoint,
            global::Vercel.AutoSDKSharedbcd2cac592a87bb7Variant1Encoding encoding,
            global::System.Collections.Generic.Dictionary<string, string> headers,
            global::Vercel.AutoSDKSharedbcd2cac592a87bb7Variant1Compression? compression,
            string? secret,
            global::Vercel.OneOf<global::Vercel.AutoSDKSharedbcd2cac592a87bb7Variant1AuthVariant1, global::Vercel.AutoSDKSharedbcd2cac592a87bb7Variant1AuthVariant2>? auth,
            bool? staticIp)
        {
            this.Type = type ?? throw new global::System.ArgumentNullException(nameof(type));
            this.Endpoint = endpoint ?? throw new global::System.ArgumentNullException(nameof(endpoint));
            this.Compression = compression;
            this.Encoding = encoding;
            this.Headers = headers ?? throw new global::System.ArgumentNullException(nameof(headers));
            this.Secret = secret;
            this.Auth = auth;
            this.StaticIp = staticIp;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoSDKSharedbcd2cac592a87bb7Variant1" /> class.
        /// </summary>
        public AutoSDKSharedbcd2cac592a87bb7Variant1()
        {
        }

    }
}