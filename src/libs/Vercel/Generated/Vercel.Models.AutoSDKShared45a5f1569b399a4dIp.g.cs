
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AutoSDKShared45a5f1569b399a4dIp
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("action")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.AutoSDKShared45a5f1569b399a4dIpActionJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vercel.AutoSDKShared45a5f1569b399a4dIpAction Action { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("hostname")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Hostname { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("ip")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Ip { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("notes")]
        public string? Notes { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoSDKShared45a5f1569b399a4dIp" /> class.
        /// </summary>
        /// <param name="action"></param>
        /// <param name="hostname"></param>
        /// <param name="id"></param>
        /// <param name="ip"></param>
        /// <param name="notes"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AutoSDKShared45a5f1569b399a4dIp(
            global::Vercel.AutoSDKShared45a5f1569b399a4dIpAction action,
            string hostname,
            string id,
            string ip,
            string? notes)
        {
            this.Action = action;
            this.Hostname = hostname ?? throw new global::System.ArgumentNullException(nameof(hostname));
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.Ip = ip ?? throw new global::System.ArgumentNullException(nameof(ip));
            this.Notes = notes;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoSDKShared45a5f1569b399a4dIp" /> class.
        /// </summary>
        public AutoSDKShared45a5f1569b399a4dIp()
        {
        }

    }
}