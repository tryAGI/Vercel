
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AutoSDKShared8e0c6598fa572badVariant21
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("apiBaseUrl")]
        public string? ApiBaseUrl { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("cloneUrl")]
        public string? CloneUrl { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("entireCloneUrl")]
        public string? EntireCloneUrl { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("owner")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Owner { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("path")]
        public string? Path { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("ref")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Ref { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("repo")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Repo { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("repoId")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string RepoId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sha")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Sha { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.AutoSDKShared8e0c6598fa572badVariant21TypeJsonConverter))]
        public global::Vercel.AutoSDKShared8e0c6598fa572badVariant21Type Type { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoSDKShared8e0c6598fa572badVariant21" /> class.
        /// </summary>
        /// <param name="owner"></param>
        /// <param name="ref"></param>
        /// <param name="repo"></param>
        /// <param name="repoId"></param>
        /// <param name="sha"></param>
        /// <param name="apiBaseUrl"></param>
        /// <param name="cloneUrl"></param>
        /// <param name="entireCloneUrl"></param>
        /// <param name="path"></param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AutoSDKShared8e0c6598fa572badVariant21(
            string owner,
            string @ref,
            string repo,
            string repoId,
            string sha,
            string? apiBaseUrl,
            string? cloneUrl,
            string? entireCloneUrl,
            string? path,
            global::Vercel.AutoSDKShared8e0c6598fa572badVariant21Type type)
        {
            this.ApiBaseUrl = apiBaseUrl;
            this.CloneUrl = cloneUrl;
            this.EntireCloneUrl = entireCloneUrl;
            this.Owner = owner ?? throw new global::System.ArgumentNullException(nameof(owner));
            this.Path = path;
            this.Ref = @ref ?? throw new global::System.ArgumentNullException(nameof(@ref));
            this.Repo = repo ?? throw new global::System.ArgumentNullException(nameof(repo));
            this.RepoId = repoId ?? throw new global::System.ArgumentNullException(nameof(repoId));
            this.Sha = sha ?? throw new global::System.ArgumentNullException(nameof(sha));
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoSDKShared8e0c6598fa572badVariant21" /> class.
        /// </summary>
        public AutoSDKShared8e0c6598fa572badVariant21()
        {
        }

    }
}