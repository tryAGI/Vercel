
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AutoSDKSharedb752ff3299ecdcf8Variant2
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
        public required global::Vercel.AutoSDKSharedb752ff3299ecdcf8Variant2Endpoint Endpoint { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("encoding")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.AutoSDKSharedb752ff3299ecdcf8Variant2EncodingJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vercel.AutoSDKSharedb752ff3299ecdcf8Variant2Encoding Encoding { get; set; }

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
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.OneOfJsonConverter<global::Vercel.AutoSDKSharedb752ff3299ecdcf8Variant2AuthVariant1, global::Vercel.AutoSDKSharedb752ff3299ecdcf8Variant2AuthVariant2>))]
        public global::Vercel.OneOf<global::Vercel.AutoSDKSharedb752ff3299ecdcf8Variant2AuthVariant1, global::Vercel.AutoSDKSharedb752ff3299ecdcf8Variant2AuthVariant2>? Auth { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoSDKSharedb752ff3299ecdcf8Variant2" /> class.
        /// </summary>
        /// <param name="type"></param>
        /// <param name="endpoint"></param>
        /// <param name="encoding"></param>
        /// <param name="headers"></param>
        /// <param name="secret"></param>
        /// <param name="auth"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AutoSDKSharedb752ff3299ecdcf8Variant2(
            string type,
            global::Vercel.AutoSDKSharedb752ff3299ecdcf8Variant2Endpoint endpoint,
            global::Vercel.AutoSDKSharedb752ff3299ecdcf8Variant2Encoding encoding,
            global::System.Collections.Generic.Dictionary<string, string> headers,
            string? secret,
            global::Vercel.OneOf<global::Vercel.AutoSDKSharedb752ff3299ecdcf8Variant2AuthVariant1, global::Vercel.AutoSDKSharedb752ff3299ecdcf8Variant2AuthVariant2>? auth)
        {
            this.Type = type ?? throw new global::System.ArgumentNullException(nameof(type));
            this.Endpoint = endpoint ?? throw new global::System.ArgumentNullException(nameof(endpoint));
            this.Encoding = encoding;
            this.Headers = headers ?? throw new global::System.ArgumentNullException(nameof(headers));
            this.Secret = secret;
            this.Auth = auth;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoSDKSharedb752ff3299ecdcf8Variant2" /> class.
        /// </summary>
        public AutoSDKSharedb752ff3299ecdcf8Variant2()
        {
        }

    }
}