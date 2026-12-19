
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AutoSDKSharedab35da6f13b8ef8e
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("approved")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Vercel.AutoSDKSharedc80f037b81a12586> Approved { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("headerName")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string HeaderName { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("kind")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.AutoSDKSharedab35da6f13b8ef8eKindJsonConverter))]
        public global::Vercel.AutoSDKSharedab35da6f13b8ef8eKind Kind { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("pending")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Vercel.AutoSDKShared6887872409fc9ce5> Pending { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("rejected")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Vercel.AutoSDKSharedc80f037b81a12586> Rejected { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoSDKSharedab35da6f13b8ef8e" /> class.
        /// </summary>
        /// <param name="approved"></param>
        /// <param name="headerName"></param>
        /// <param name="id"></param>
        /// <param name="pending"></param>
        /// <param name="rejected"></param>
        /// <param name="kind"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AutoSDKSharedab35da6f13b8ef8e(
            global::System.Collections.Generic.IList<global::Vercel.AutoSDKSharedc80f037b81a12586> approved,
            string headerName,
            string id,
            global::System.Collections.Generic.IList<global::Vercel.AutoSDKShared6887872409fc9ce5> pending,
            global::System.Collections.Generic.IList<global::Vercel.AutoSDKSharedc80f037b81a12586> rejected,
            global::Vercel.AutoSDKSharedab35da6f13b8ef8eKind kind)
        {
            this.Approved = approved ?? throw new global::System.ArgumentNullException(nameof(approved));
            this.HeaderName = headerName ?? throw new global::System.ArgumentNullException(nameof(headerName));
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.Kind = kind;
            this.Pending = pending ?? throw new global::System.ArgumentNullException(nameof(pending));
            this.Rejected = rejected ?? throw new global::System.ArgumentNullException(nameof(rejected));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoSDKSharedab35da6f13b8ef8e" /> class.
        /// </summary>
        public AutoSDKSharedab35da6f13b8ef8e()
        {
        }

    }
}