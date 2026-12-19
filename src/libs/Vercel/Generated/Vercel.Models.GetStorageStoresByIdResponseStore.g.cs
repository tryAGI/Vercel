
#nullable enable

namespace Vercel
{
    /// <summary>
    /// The fields `SerializedStoreBase` picks from the store record, restated so that the OpenAPI spec documents them. The OpenAPI generator reads each property's type where it is declared. These fields are declared on the generic `DynamoDbStoreBase&lt;T, S&gt;`, eg. `type: T`, and the generator can't convert an unresolved type parameter. It then drops every picked field, so the spec listed no `id` or `name` for a store. Intersect a serialized store with this type where a handler sends it. The generator reads these declarations instead, and assigning a serialized store fails to compile if a field here stops matching the store record.
    /// </summary>
    public sealed partial class GetStorageStoresByIdResponseStore
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("projectFilter")]
        public global::Vercel.GetStorageStoresByIdResponseStoreProjectFilter? ProjectFilter { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("projectsMetadata")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Vercel.GetStorageStoresByIdResponseStoreProjectsMetadataItem> ProjectsMetadata { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.GetStorageStoresByIdResponseStoreStatusJsonConverter))]
        public global::Vercel.GetStorageStoresByIdResponseStoreStatus? Status { get; set; }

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
        [global::System.Text.Json.Serialization.JsonPropertyName("billingState")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.GetStorageStoresByIdResponseStoreBillingStateJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vercel.GetStorageStoresByIdResponseStoreBillingState BillingState { get; set; }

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
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.GetStorageStoresByIdResponseStoreTypeJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vercel.GetStorageStoresByIdResponseStoreType Type { get; set; }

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
        /// Initializes a new instance of the <see cref="GetStorageStoresByIdResponseStore" /> class.
        /// </summary>
        /// <param name="projectsMetadata"></param>
        /// <param name="usageQuotaExceeded"></param>
        /// <param name="billingState"></param>
        /// <param name="createdAt"></param>
        /// <param name="id"></param>
        /// <param name="name"></param>
        /// <param name="ownerId"></param>
        /// <param name="type"></param>
        /// <param name="projectFilter"></param>
        /// <param name="status"></param>
        /// <param name="totalConnectedProjects"></param>
        /// <param name="inactiveDeletesAt"></param>
        /// <param name="locked"></param>
        /// <param name="lockedUpdatedAt"></param>
        /// <param name="lockedUpdatedBy"></param>
        /// <param name="updatedAt"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetStorageStoresByIdResponseStore(
            global::System.Collections.Generic.IList<global::Vercel.GetStorageStoresByIdResponseStoreProjectsMetadataItem> projectsMetadata,
            bool usageQuotaExceeded,
            global::Vercel.GetStorageStoresByIdResponseStoreBillingState billingState,
            double createdAt,
            string id,
            string name,
            string ownerId,
            global::Vercel.GetStorageStoresByIdResponseStoreType type,
            global::Vercel.GetStorageStoresByIdResponseStoreProjectFilter? projectFilter,
            global::Vercel.GetStorageStoresByIdResponseStoreStatus? status,
            double? totalConnectedProjects,
            double? inactiveDeletesAt,
            bool? locked,
            double? lockedUpdatedAt,
            string? lockedUpdatedBy,
            double? updatedAt)
        {
            this.ProjectFilter = projectFilter;
            this.ProjectsMetadata = projectsMetadata ?? throw new global::System.ArgumentNullException(nameof(projectsMetadata));
            this.Status = status;
            this.TotalConnectedProjects = totalConnectedProjects;
            this.UsageQuotaExceeded = usageQuotaExceeded;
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
        /// Initializes a new instance of the <see cref="GetStorageStoresByIdResponseStore" /> class.
        /// </summary>
        public GetStorageStoresByIdResponseStore()
        {
        }

    }
}