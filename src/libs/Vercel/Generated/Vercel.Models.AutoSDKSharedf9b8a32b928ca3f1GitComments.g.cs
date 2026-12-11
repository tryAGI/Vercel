
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AutoSDKSharedf9b8a32b928ca3f1GitComments
    {
        /// <summary>
        /// Whether the Vercel bot should comment on commits
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("onCommit")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool OnCommit { get; set; }

        /// <summary>
        /// Whether the Vercel bot should comment on PRs
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("onPullRequest")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool OnPullRequest { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoSDKSharedf9b8a32b928ca3f1GitComments" /> class.
        /// </summary>
        /// <param name="onCommit">
        /// Whether the Vercel bot should comment on commits
        /// </param>
        /// <param name="onPullRequest">
        /// Whether the Vercel bot should comment on PRs
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AutoSDKSharedf9b8a32b928ca3f1GitComments(
            bool onCommit,
            bool onPullRequest)
        {
            this.OnCommit = onCommit;
            this.OnPullRequest = onPullRequest;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoSDKSharedf9b8a32b928ca3f1GitComments" /> class.
        /// </summary>
        public AutoSDKSharedf9b8a32b928ca3f1GitComments()
        {
        }

    }
}