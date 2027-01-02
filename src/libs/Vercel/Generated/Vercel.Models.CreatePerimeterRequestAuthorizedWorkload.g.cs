
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CreatePerimeterRequestAuthorizedWorkload
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("ownerId")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string OwnerId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("projectId")]
        public string? ProjectId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("allProjects")]
        public bool? AllProjects { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("workloadType")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string WorkloadType { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreatePerimeterRequestAuthorizedWorkload" /> class.
        /// </summary>
        /// <param name="ownerId"></param>
        /// <param name="workloadType"></param>
        /// <param name="projectId"></param>
        /// <param name="allProjects"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreatePerimeterRequestAuthorizedWorkload(
            string ownerId,
            string workloadType,
            string? projectId,
            bool? allProjects)
        {
            this.OwnerId = ownerId ?? throw new global::System.ArgumentNullException(nameof(ownerId));
            this.ProjectId = projectId;
            this.AllProjects = allProjects;
            this.WorkloadType = workloadType ?? throw new global::System.ArgumentNullException(nameof(workloadType));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreatePerimeterRequestAuthorizedWorkload" /> class.
        /// </summary>
        public CreatePerimeterRequestAuthorizedWorkload()
        {
        }

    }
}