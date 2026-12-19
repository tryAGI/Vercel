
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AutoSDKSharedd665b271bae042f3
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("invocationId")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string InvocationId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("attempt")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double Attempt { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("teamId")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string TeamId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("source")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.AnyOfJsonConverter<global::Vercel.AutoSDKSharedd665b271bae042f3SourceVariant1, global::Vercel.AutoSDKSharedd665b271bae042f3SourceVariant2>))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vercel.AnyOf<global::Vercel.AutoSDKSharedd665b271bae042f3SourceVariant1, global::Vercel.AutoSDKSharedd665b271bae042f3SourceVariant2> Source { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("createdAt")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double CreatedAt { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("repositoryKey")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string RepositoryKey { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("ref")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Ref { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("commitSha")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string CommitSha { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("skipped")]
        public global::Vercel.AutoSDKSharedd665b271bae042f3Skipped? Skipped { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("bootstrappingStarted")]
        public global::Vercel.AutoSDKSharedd665b271bae042f3BootstrappingStarted? BootstrappingStarted { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("bootstrappingFailed")]
        public global::Vercel.AutoSDKSharedd665b271bae042f3BootstrappingFailed? BootstrappingFailed { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sandboxSnapshotted")]
        public global::Vercel.AutoSDKSharedd665b271bae042f3SandboxSnapshotted? SandboxSnapshotted { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sandboxNamed")]
        public global::Vercel.AutoSDKSharedd665b271bae042f3SandboxNamed? SandboxNamed { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("jobDefinitionsCreated")]
        public global::Vercel.AutoSDKSharedd665b271bae042f3JobDefinitionsCreated? JobDefinitionsCreated { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("completed")]
        public global::Vercel.AutoSDKSharedd665b271bae042f3Completed? Completed { get; set; }

        /// <summary>
        /// The terminal setup result. Omitted while invocation setup is still running, and when the invocation was canceled before setup finished.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("setupConclusion")]
        public global::Vercel.AutoSDKSharedd665b271bae042f3SetupConclusion? SetupConclusion { get; set; }

        /// <summary>
        /// The aggregate outcome of every job in the invocation. Omitted while jobs are still running. Any canceled job → "canceled"; else any failed job → "failed"; any (non-cascade) skipped job → "skipped"; else "succeeded". Present on completed invocations written after the field shipped; absent on older rows.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("runConclusion")]
        public global::Vercel.AutoSDKSharedd665b271bae042f3RunConclusion? RunConclusion { get; set; }

        /// <summary>
        /// Who asked to end the invocation early, when, and how. Present from the moment of the request, so an invocation that has it and is still in progress is being canceled or stopped.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("cancellation")]
        public global::Vercel.AutoSDKSharedd665b271bae042f3Cancellation? Cancellation { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Status { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoSDKSharedd665b271bae042f3" /> class.
        /// </summary>
        /// <param name="invocationId"></param>
        /// <param name="attempt"></param>
        /// <param name="teamId"></param>
        /// <param name="source"></param>
        /// <param name="createdAt"></param>
        /// <param name="repositoryKey"></param>
        /// <param name="ref"></param>
        /// <param name="commitSha"></param>
        /// <param name="status"></param>
        /// <param name="skipped"></param>
        /// <param name="bootstrappingStarted"></param>
        /// <param name="bootstrappingFailed"></param>
        /// <param name="sandboxSnapshotted"></param>
        /// <param name="sandboxNamed"></param>
        /// <param name="jobDefinitionsCreated"></param>
        /// <param name="completed"></param>
        /// <param name="setupConclusion">
        /// The terminal setup result. Omitted while invocation setup is still running, and when the invocation was canceled before setup finished.
        /// </param>
        /// <param name="runConclusion">
        /// The aggregate outcome of every job in the invocation. Omitted while jobs are still running. Any canceled job → "canceled"; else any failed job → "failed"; any (non-cascade) skipped job → "skipped"; else "succeeded". Present on completed invocations written after the field shipped; absent on older rows.
        /// </param>
        /// <param name="cancellation">
        /// Who asked to end the invocation early, when, and how. Present from the moment of the request, so an invocation that has it and is still in progress is being canceled or stopped.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AutoSDKSharedd665b271bae042f3(
            string invocationId,
            double attempt,
            string teamId,
            global::Vercel.AnyOf<global::Vercel.AutoSDKSharedd665b271bae042f3SourceVariant1, global::Vercel.AutoSDKSharedd665b271bae042f3SourceVariant2> source,
            double createdAt,
            string repositoryKey,
            string @ref,
            string commitSha,
            string status,
            global::Vercel.AutoSDKSharedd665b271bae042f3Skipped? skipped,
            global::Vercel.AutoSDKSharedd665b271bae042f3BootstrappingStarted? bootstrappingStarted,
            global::Vercel.AutoSDKSharedd665b271bae042f3BootstrappingFailed? bootstrappingFailed,
            global::Vercel.AutoSDKSharedd665b271bae042f3SandboxSnapshotted? sandboxSnapshotted,
            global::Vercel.AutoSDKSharedd665b271bae042f3SandboxNamed? sandboxNamed,
            global::Vercel.AutoSDKSharedd665b271bae042f3JobDefinitionsCreated? jobDefinitionsCreated,
            global::Vercel.AutoSDKSharedd665b271bae042f3Completed? completed,
            global::Vercel.AutoSDKSharedd665b271bae042f3SetupConclusion? setupConclusion,
            global::Vercel.AutoSDKSharedd665b271bae042f3RunConclusion? runConclusion,
            global::Vercel.AutoSDKSharedd665b271bae042f3Cancellation? cancellation)
        {
            this.InvocationId = invocationId ?? throw new global::System.ArgumentNullException(nameof(invocationId));
            this.Attempt = attempt;
            this.TeamId = teamId ?? throw new global::System.ArgumentNullException(nameof(teamId));
            this.Source = source;
            this.CreatedAt = createdAt;
            this.RepositoryKey = repositoryKey ?? throw new global::System.ArgumentNullException(nameof(repositoryKey));
            this.Ref = @ref ?? throw new global::System.ArgumentNullException(nameof(@ref));
            this.CommitSha = commitSha ?? throw new global::System.ArgumentNullException(nameof(commitSha));
            this.Skipped = skipped;
            this.BootstrappingStarted = bootstrappingStarted;
            this.BootstrappingFailed = bootstrappingFailed;
            this.SandboxSnapshotted = sandboxSnapshotted;
            this.SandboxNamed = sandboxNamed;
            this.JobDefinitionsCreated = jobDefinitionsCreated;
            this.Completed = completed;
            this.SetupConclusion = setupConclusion;
            this.RunConclusion = runConclusion;
            this.Cancellation = cancellation;
            this.Status = status;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoSDKSharedd665b271bae042f3" /> class.
        /// </summary>
        public AutoSDKSharedd665b271bae042f3()
        {
        }

    }
}