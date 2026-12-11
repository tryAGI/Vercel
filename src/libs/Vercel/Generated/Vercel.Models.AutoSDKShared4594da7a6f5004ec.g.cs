
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AutoSDKShared4594da7a6f5004ec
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
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.AnyOfJsonConverter<global::Vercel.AutoSDKShared4594da7a6f5004ecSourceVariant1, global::Vercel.AutoSDKShared4594da7a6f5004ecSourceVariant2>))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vercel.AnyOf<global::Vercel.AutoSDKShared4594da7a6f5004ecSourceVariant1, global::Vercel.AutoSDKShared4594da7a6f5004ecSourceVariant2> Source { get; set; }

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
        public global::Vercel.AutoSDKShared4594da7a6f5004ecSkipped? Skipped { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("bootstrappingStarted")]
        public global::Vercel.AutoSDKShared4594da7a6f5004ecBootstrappingStarted? BootstrappingStarted { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("bootstrappingFailed")]
        public global::Vercel.AutoSDKShared4594da7a6f5004ecBootstrappingFailed? BootstrappingFailed { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sandboxSnapshotted")]
        public global::Vercel.AutoSDKShared4594da7a6f5004ecSandboxSnapshotted? SandboxSnapshotted { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sandboxNamed")]
        public global::Vercel.AutoSDKShared4594da7a6f5004ecSandboxNamed? SandboxNamed { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("jobDefinitionsCreated")]
        public global::Vercel.AutoSDKShared4594da7a6f5004ecJobDefinitionsCreated? JobDefinitionsCreated { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("completed")]
        public global::Vercel.AutoSDKShared4594da7a6f5004ecCompleted? Completed { get; set; }

        /// <summary>
        /// The terminal setup result. Omitted while invocation setup is still running, and when the invocation was canceled before setup finished.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("setupConclusion")]
        public global::Vercel.AutoSDKShared4594da7a6f5004ecSetupConclusion? SetupConclusion { get; set; }

        /// <summary>
        /// The aggregate outcome of every job in the invocation. Omitted while jobs are still running. Any canceled job → "canceled"; else any failed job → "failed"; any (non-cascade) skipped job → "skipped"; else "succeeded". Present on completed invocations written after the field shipped; absent on older rows.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("runConclusion")]
        public global::Vercel.AutoSDKShared4594da7a6f5004ecRunConclusion? RunConclusion { get; set; }

        /// <summary>
        /// Who asked to end the invocation early, when, and how. Present from the moment of the request, so an invocation that has it and is still in progress is being canceled or stopped.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("cancellation")]
        public global::Vercel.AutoSDKShared4594da7a6f5004ecCancellation? Cancellation { get; set; }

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
        /// Initializes a new instance of the <see cref="AutoSDKShared4594da7a6f5004ec" /> class.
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
        public AutoSDKShared4594da7a6f5004ec(
            string invocationId,
            double attempt,
            string teamId,
            global::Vercel.AnyOf<global::Vercel.AutoSDKShared4594da7a6f5004ecSourceVariant1, global::Vercel.AutoSDKShared4594da7a6f5004ecSourceVariant2> source,
            double createdAt,
            string repositoryKey,
            string @ref,
            string commitSha,
            string status,
            global::Vercel.AutoSDKShared4594da7a6f5004ecSkipped? skipped,
            global::Vercel.AutoSDKShared4594da7a6f5004ecBootstrappingStarted? bootstrappingStarted,
            global::Vercel.AutoSDKShared4594da7a6f5004ecBootstrappingFailed? bootstrappingFailed,
            global::Vercel.AutoSDKShared4594da7a6f5004ecSandboxSnapshotted? sandboxSnapshotted,
            global::Vercel.AutoSDKShared4594da7a6f5004ecSandboxNamed? sandboxNamed,
            global::Vercel.AutoSDKShared4594da7a6f5004ecJobDefinitionsCreated? jobDefinitionsCreated,
            global::Vercel.AutoSDKShared4594da7a6f5004ecCompleted? completed,
            global::Vercel.AutoSDKShared4594da7a6f5004ecSetupConclusion? setupConclusion,
            global::Vercel.AutoSDKShared4594da7a6f5004ecRunConclusion? runConclusion,
            global::Vercel.AutoSDKShared4594da7a6f5004ecCancellation? cancellation)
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
        /// Initializes a new instance of the <see cref="AutoSDKShared4594da7a6f5004ec" /> class.
        /// </summary>
        public AutoSDKShared4594da7a6f5004ec()
        {
        }

    }
}