
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Routing Middleware for this service.
    /// </summary>
    public sealed partial class AutoSDKSharede7d33d701f02471fProxy
    {
        /// <summary>
        /// A `.js` or `.ts` file path, or a Python `module:attr` entrypoint. Relative to the project root for the top-level `proxy`, and to the service's `root` for a service's `proxy`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("entrypoint")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Entrypoint { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("matcher")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.OneOfJsonConverter<string, global::System.Collections.Generic.IList<string>>))]
        public global::Vercel.OneOf<string, global::System.Collections.Generic.IList<string>>? Matcher { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoSDKSharede7d33d701f02471fProxy" /> class.
        /// </summary>
        /// <param name="entrypoint">
        /// A `.js` or `.ts` file path, or a Python `module:attr` entrypoint. Relative to the project root for the top-level `proxy`, and to the service's `root` for a service's `proxy`.
        /// </param>
        /// <param name="matcher"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AutoSDKSharede7d33d701f02471fProxy(
            string entrypoint,
            global::Vercel.OneOf<string, global::System.Collections.Generic.IList<string>>? matcher)
        {
            this.Entrypoint = entrypoint ?? throw new global::System.ArgumentNullException(nameof(entrypoint));
            this.Matcher = matcher;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoSDKSharede7d33d701f02471fProxy" /> class.
        /// </summary>
        public AutoSDKSharede7d33d701f02471fProxy()
        {
        }

    }
}