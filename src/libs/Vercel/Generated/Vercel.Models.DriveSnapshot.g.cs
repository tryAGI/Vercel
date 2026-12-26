
#nullable enable

namespace Vercel
{
    /// <summary>
    /// This object contains information related to a Vercel Sandbox Drive Snapshot.
    /// </summary>
    public sealed partial class DriveSnapshot
    {
        /// <summary>
        /// The time when the drive snapshot was created, in milliseconds since the epoch.<br/>
        /// Example: 1750344501629L
        /// </summary>
        /// <example>1750344501629L</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("createdAt")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double CreatedAt { get; set; }

        /// <summary>
        /// The ID of the drive that this snapshot was created from.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("driveId")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string DriveId { get; set; }

        /// <summary>
        /// The name of the drive that this snapshot was created from.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("driveName")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string DriveName { get; set; }

        /// <summary>
        /// The unique drive snapshot ID.<br/>
        /// Example: drive_snap_abc123
        /// </summary>
        /// <example>drive_snap_abc123</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        /// The drive snapshot size in bytes.<br/>
        /// Example: 1099511627776L
        /// </summary>
        /// <example>1099511627776L</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("maxSizeBytes")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double MaxSizeBytes { get; set; }

        /// <summary>
        /// The unique drive snapshot name within the drive.<br/>
        /// Example: backup
        /// </summary>
        /// <example>backup</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        /// The project that owns the drive.<br/>
        /// Example: prj_abc123
        /// </summary>
        /// <example>prj_abc123</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("projectId")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string ProjectId { get; set; }

        /// <summary>
        /// The region where the drive snapshot is stored.<br/>
        /// Example: iad1
        /// </summary>
        /// <example>iad1</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("region")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Region { get; set; }

        /// <summary>
        /// The measured snapshot size in bytes.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sizeBytes")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double SizeBytes { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="DriveSnapshot" /> class.
        /// </summary>
        /// <param name="createdAt">
        /// The time when the drive snapshot was created, in milliseconds since the epoch.<br/>
        /// Example: 1750344501629L
        /// </param>
        /// <param name="driveId">
        /// The ID of the drive that this snapshot was created from.
        /// </param>
        /// <param name="driveName">
        /// The name of the drive that this snapshot was created from.
        /// </param>
        /// <param name="id">
        /// The unique drive snapshot ID.<br/>
        /// Example: drive_snap_abc123
        /// </param>
        /// <param name="maxSizeBytes">
        /// The drive snapshot size in bytes.<br/>
        /// Example: 1099511627776L
        /// </param>
        /// <param name="name">
        /// The unique drive snapshot name within the drive.<br/>
        /// Example: backup
        /// </param>
        /// <param name="projectId">
        /// The project that owns the drive.<br/>
        /// Example: prj_abc123
        /// </param>
        /// <param name="region">
        /// The region where the drive snapshot is stored.<br/>
        /// Example: iad1
        /// </param>
        /// <param name="sizeBytes">
        /// The measured snapshot size in bytes.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public DriveSnapshot(
            double createdAt,
            string driveId,
            string driveName,
            string id,
            double maxSizeBytes,
            string name,
            string projectId,
            string region,
            double sizeBytes)
        {
            this.CreatedAt = createdAt;
            this.DriveId = driveId ?? throw new global::System.ArgumentNullException(nameof(driveId));
            this.DriveName = driveName ?? throw new global::System.ArgumentNullException(nameof(driveName));
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.MaxSizeBytes = maxSizeBytes;
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.ProjectId = projectId ?? throw new global::System.ArgumentNullException(nameof(projectId));
            this.Region = region ?? throw new global::System.ArgumentNullException(nameof(region));
            this.SizeBytes = sizeBytes;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DriveSnapshot" /> class.
        /// </summary>
        public DriveSnapshot()
        {
        }

    }
}