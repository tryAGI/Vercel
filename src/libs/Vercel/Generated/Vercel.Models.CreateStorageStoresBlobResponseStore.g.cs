
#nullable enable

namespace Vercel
{
    /// <summary>
    /// OpenApiStoreFields for a Blob store. Not a type parameter on OpenApiStoreFields, since the generator can't read those (see above).
    /// </summary>
    public sealed partial class CreateStorageStoresBlobResponseStore
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("projectFilter")]
        public global::Vercel.CreateStorageStoresBlobResponseStoreProjectFilter? ProjectFilter { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("projectsMetadata")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Vercel.CreateStorageStoresBlobResponseStoreProjectsMetadataItem> ProjectsMetadata { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.CreateStorageStoresBlobResponseStoreStatusJsonConverter))]
        public global::Vercel.CreateStorageStoresBlobResponseStoreStatus? Status { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("totalConnectedProjects")]
        public double? TotalConnectedProjects { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("usageQuotaExceeded")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool UsageQuotaExceeded { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("access")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.CreateStorageStoresBlobResponseStoreAccessJsonConverter))]
        public global::Vercel.CreateStorageStoresBlobResponseStoreAccess? Access { get; set; }

        /// <summary>
        /// A project-default store is a private blob store that is lazily created per-project, uses OIDC auth instead of read-write tokens, and cannot be modified through standard store mutation APIs. Undefined for legacy stores.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("kind")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.CreateStorageStoresBlobResponseStoreKindJsonConverter))]
        public global::Vercel.CreateStorageStoresBlobResponseStoreKind? Kind { get; set; }

        /// <summary>
        /// The project this store is scoped to. Set for project-default stores and user-created stores with enforced project association.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("projectId")]
        public string? ProjectId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("count")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double Count { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("isTokenExpired")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool IsTokenExpired { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("region")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.CreateStorageStoresBlobResponseStoreRegionJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vercel.CreateStorageStoresBlobResponseStoreRegion Region { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("size")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double Size { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("billingState")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.CreateStorageStoresBlobResponseStoreBillingStateJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vercel.CreateStorageStoresBlobResponseStoreBillingState BillingState { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("createdAt")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double CreatedAt { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("inactiveDeletesAt")]
        public double? InactiveDeletesAt { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("locked")]
        public bool? Locked { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("lockedUpdatedAt")]
        public double? LockedUpdatedAt { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("lockedUpdatedBy")]
        public string? LockedUpdatedBy { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("ownerId")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string OwnerId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.CreateStorageStoresBlobResponseStoreTypeJsonConverter))]
        public global::Vercel.CreateStorageStoresBlobResponseStoreType Type { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("updatedAt")]
        public double? UpdatedAt { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateStorageStoresBlobResponseStore" /> class.
        /// </summary>
        /// <param name="projectsMetadata"></param>
        /// <param name="usageQuotaExceeded"></param>
        /// <param name="count"></param>
        /// <param name="isTokenExpired"></param>
        /// <param name="region"></param>
        /// <param name="size"></param>
        /// <param name="billingState"></param>
        /// <param name="createdAt"></param>
        /// <param name="id"></param>
        /// <param name="name"></param>
        /// <param name="ownerId"></param>
        /// <param name="projectFilter"></param>
        /// <param name="status"></param>
        /// <param name="totalConnectedProjects"></param>
        /// <param name="access"></param>
        /// <param name="kind">
        /// A project-default store is a private blob store that is lazily created per-project, uses OIDC auth instead of read-write tokens, and cannot be modified through standard store mutation APIs. Undefined for legacy stores.
        /// </param>
        /// <param name="projectId">
        /// The project this store is scoped to. Set for project-default stores and user-created stores with enforced project association.
        /// </param>
        /// <param name="inactiveDeletesAt"></param>
        /// <param name="locked"></param>
        /// <param name="lockedUpdatedAt"></param>
        /// <param name="lockedUpdatedBy"></param>
        /// <param name="type"></param>
        /// <param name="updatedAt"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateStorageStoresBlobResponseStore(
            global::System.Collections.Generic.IList<global::Vercel.CreateStorageStoresBlobResponseStoreProjectsMetadataItem> projectsMetadata,
            bool usageQuotaExceeded,
            double count,
            bool isTokenExpired,
            global::Vercel.CreateStorageStoresBlobResponseStoreRegion region,
            double size,
            global::Vercel.CreateStorageStoresBlobResponseStoreBillingState billingState,
            double createdAt,
            string id,
            string name,
            string ownerId,
            global::Vercel.CreateStorageStoresBlobResponseStoreProjectFilter? projectFilter,
            global::Vercel.CreateStorageStoresBlobResponseStoreStatus? status,
            double? totalConnectedProjects,
            global::Vercel.CreateStorageStoresBlobResponseStoreAccess? access,
            global::Vercel.CreateStorageStoresBlobResponseStoreKind? kind,
            string? projectId,
            double? inactiveDeletesAt,
            bool? locked,
            double? lockedUpdatedAt,
            string? lockedUpdatedBy,
            global::Vercel.CreateStorageStoresBlobResponseStoreType type,
            double? updatedAt)
        {
            this.ProjectFilter = projectFilter;
            this.ProjectsMetadata = projectsMetadata ?? throw new global::System.ArgumentNullException(nameof(projectsMetadata));
            this.Status = status;
            this.TotalConnectedProjects = totalConnectedProjects;
            this.UsageQuotaExceeded = usageQuotaExceeded;
            this.Access = access;
            this.Kind = kind;
            this.ProjectId = projectId;
            this.Count = count;
            this.IsTokenExpired = isTokenExpired;
            this.Region = region;
            this.Size = size;
            this.BillingState = billingState;
            this.CreatedAt = createdAt;
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.InactiveDeletesAt = inactiveDeletesAt;
            this.Locked = locked;
            this.LockedUpdatedAt = lockedUpdatedAt;
            this.LockedUpdatedBy = lockedUpdatedBy;
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.OwnerId = ownerId ?? throw new global::System.ArgumentNullException(nameof(ownerId));
            this.Type = type;
            this.UpdatedAt = updatedAt;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateStorageStoresBlobResponseStore" /> class.
        /// </summary>
        public CreateStorageStoresBlobResponseStore()
        {
        }

    }
}