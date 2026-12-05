
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AutoSDKShared20e1917afdeedd3fLivenessProbeHttpGet
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("host")]
        public string? Host { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("httpHeaders")]
        public global::System.Collections.Generic.IList<global::Vercel.AutoSDKShared20e1917afdeedd3fLivenessProbeHttpGetHttpHeader>? HttpHeaders { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("path")]
        public string? Path { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("port")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double Port { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("scheme")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.AutoSDKShared20e1917afdeedd3fLivenessProbeHttpGetSchemeJsonConverter))]
        public global::Vercel.AutoSDKShared20e1917afdeedd3fLivenessProbeHttpGetScheme? Scheme { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoSDKShared20e1917afdeedd3fLivenessProbeHttpGet" /> class.
        /// </summary>
        /// <param name="port"></param>
        /// <param name="host"></param>
        /// <param name="httpHeaders"></param>
        /// <param name="path"></param>
        /// <param name="scheme"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AutoSDKShared20e1917afdeedd3fLivenessProbeHttpGet(
            double port,
            string? host,
            global::System.Collections.Generic.IList<global::Vercel.AutoSDKShared20e1917afdeedd3fLivenessProbeHttpGetHttpHeader>? httpHeaders,
            string? path,
            global::Vercel.AutoSDKShared20e1917afdeedd3fLivenessProbeHttpGetScheme? scheme)
        {
            this.Host = host;
            this.HttpHeaders = httpHeaders;
            this.Path = path;
            this.Port = port;
            this.Scheme = scheme;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoSDKShared20e1917afdeedd3fLivenessProbeHttpGet" /> class.
        /// </summary>
        public AutoSDKShared20e1917afdeedd3fLivenessProbeHttpGet()
        {
        }

    }
}