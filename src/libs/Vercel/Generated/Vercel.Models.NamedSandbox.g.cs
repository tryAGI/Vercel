
#nullable enable

namespace Vercel
{
    /// <summary>
    /// This object contains information related to a Vercel NamedSandbox.
    /// </summary>
    public sealed partial class NamedSandbox
    {
        /// <summary>
        /// CPU architecture of the sandbox. This value does not change.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("architecture")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.NamedSandboxArchitectureJsonConverter))]
        public global::Vercel.NamedSandboxArchitecture? Architecture { get; set; }

        /// <summary>
        /// The time when the named sandbox was created, in milliseconds since the epoch.<br/>
        /// Example: 1750344501629L
        /// </summary>
        /// <example>1750344501629L</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("createdAt")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double CreatedAt { get; set; }

        /// <summary>
        /// The Vercel managed credentials the sandbox has configured. Absent when it has none.<br/>
        /// Example: {"npm":true}
        /// </summary>
        /// <example>{"npm":true}</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("credentials")]
        public global::Vercel.NamedSandboxCredentials? Credentials { get; set; }

        /// <summary>
        /// Current session ID the sandbox is pointing to.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("currentSessionId")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string CurrentSessionId { get; set; }

        /// <summary>
        /// Current snapshot ID that the named sandbox is pointing to.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("currentSnapshotId")]
        public string? CurrentSnapshotId { get; set; }

        /// <summary>
        /// The working directory of the sandbox.<br/>
        /// Example: /vercel/sandbox
        /// </summary>
        /// <example>/vercel/sandbox</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("cwd")]
        public string? Cwd { get; set; }

        /// <summary>
        /// The time at which the currently running sandbox will time out, in milliseconds since the epoch. Only present while a session is running.<br/>
        /// Example: 1750344801629L
        /// </summary>
        /// <example>1750344801629L</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("expiresAt")]
        public double? ExpiresAt { get; set; }

        /// <summary>
        /// How long before a session expires, in milliseconds, the `sandbox.session.expiring` webhook is sent. It affects only that webhook. When a deadline is closer than the lead time, the webhook is sent right away: at the start of a session whose timeout is shorter, and after each extension that leaves the deadline within the lead time.<br/>
        /// Example: 60000
        /// </summary>
        /// <example>60000</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("expiryNotificationLeadTime")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double ExpiryNotificationLeadTime { get; set; }

        /// <summary>
        /// The regions the sandbox fails over to. Empty when it does not fail over.<br/>
        /// Example: [sfo1, cle1]
        /// </summary>
        /// <example>[sfo1, cle1]</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("failoverRegions")]
        public global::System.Collections.Generic.IList<global::Vercel.NamedSandboxFailoverRegion>? FailoverRegions { get; set; }

        /// <summary>
        /// Owner-qualified, digest-pinned reference of the container image the sandbox was created from ("{team}/{project}/{repository}@{manifestDigest}").<br/>
        /// Example: my-team/my-project/my-repo@sha256:2c4e8f9a1b3d5e7f091a2b3c4d5e6f708192a3b4c5d6e7f8091a2b3c4d5e6f708
        /// </summary>
        /// <example>my-team/my-project/my-repo@sha256:2c4e8f9a1b3d5e7f091a2b3c4d5e6f708192a3b4c5d6e7f8091a2b3c4d5e6f708</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("image")]
        public string? Image { get; set; }

        /// <summary>
        /// Keep-last snapshot configuration.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("keepLastSnapshots")]
        public global::Vercel.NamedSandboxKeepLastSnapshots? KeepLastSnapshots { get; set; }

        /// <summary>
        /// Memory allocated in MB.<br/>
        /// Example: 1024
        /// </summary>
        /// <example>1024</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("memory")]
        public double? Memory { get; set; }

        /// <summary>
        /// Key-value pairs of mount path and drive.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("mounts")]
        public global::System.Collections.Generic.Dictionary<string, global::Vercel.NamedSandboxMounts2>? Mounts { get; set; }

        /// <summary>
        /// The unique identifier of the sandbox.<br/>
        /// Example: my-sandbox
        /// </summary>
        /// <example>my-sandbox</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        /// The Connect network id for the target Secure Compute private network.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("networkId")]
        public string? NetworkId { get; set; }

        /// <summary>
        /// Network policy configuration.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("networkPolicy")]
        public global::Vercel.NamedSandboxNetworkPolicy? NetworkPolicy { get; set; }

        /// <summary>
        /// Whether the sandbox persists its state across restarts via automatic snapshots.<br/>
        /// Example: true
        /// </summary>
        /// <example>true</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("persistent")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool Persistent { get; set; }

        /// <summary>
        /// The region the sandbox is pinned to: the region stored on the sandbox, otherwise the platform default. Where a running session actually landed is reported by `session.region`.<br/>
        /// Example: iad1
        /// </summary>
        /// <example>iad1</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("region")]
        public string? Region { get; set; }

        /// <summary>
        /// Runtime identifier.<br/>
        /// Example: node22
        /// </summary>
        /// <example>node22</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("runtime")]
        public string? Runtime { get; set; }

        /// <summary>
        /// Default snapshot expiration time in milliseconds. 0 means no expiration.<br/>
        /// Example: 604800000
        /// </summary>
        /// <example>604800000</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("snapshotExpiration")]
        public double? SnapshotExpiration { get; set; }

        /// <summary>
        /// The status of the current sandbox.<br/>
        /// Example: running
        /// </summary>
        /// <example>running</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.NamedSandboxStatusJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vercel.NamedSandboxStatus Status { get; set; }

        /// <summary>
        /// The time when the sandbox status was last updated, in milliseconds since the epoch.<br/>
        /// Example: 1750344501629L
        /// </summary>
        /// <example>1750344501629L</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("statusUpdatedAt")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double StatusUpdatedAt { get; set; }

        /// <summary>
        /// Key-value tags attached to the named sandbox.<br/>
        /// Example: {"team":"hive","user":"bob"}
        /// </summary>
        /// <example>{"team":"hive","user":"bob"}</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("tags")]
        public global::System.Collections.Generic.Dictionary<string, string>? Tags { get; set; }

        /// <summary>
        /// Timeout in milliseconds.<br/>
        /// Example: 300000
        /// </summary>
        /// <example>300000</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("timeout")]
        public double? Timeout { get; set; }

        /// <summary>
        /// Cumulative active CPU duration in milliseconds across all sandbox runs.<br/>
        /// Example: 5000
        /// </summary>
        /// <example>5000</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("totalActiveCpuDurationMs")]
        public double? TotalActiveCpuDurationMs { get; set; }

        /// <summary>
        /// Cumulative wall-clock duration in milliseconds across all sandbox runs.<br/>
        /// Example: 60000
        /// </summary>
        /// <example>60000</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("totalDurationMs")]
        public double? TotalDurationMs { get; set; }

        /// <summary>
        /// Cumulative egress bytes across all sandbox runs.<br/>
        /// Example: 4096
        /// </summary>
        /// <example>4096</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("totalEgressBytes")]
        public double? TotalEgressBytes { get; set; }

        /// <summary>
        /// Cumulative ingress bytes across all sandbox runs.<br/>
        /// Example: 2048
        /// </summary>
        /// <example>2048</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("totalIngressBytes")]
        public double? TotalIngressBytes { get; set; }

        /// <summary>
        /// The time when the named sandbox was last updated, in milliseconds since the epoch.<br/>
        /// Example: 1750344501629L
        /// </summary>
        /// <example>1750344501629L</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("updatedAt")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double UpdatedAt { get; set; }

        /// <summary>
        /// Number of virtual CPUs allocated.<br/>
        /// Example: 2
        /// </summary>
        /// <example>2</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("vcpus")]
        public double? Vcpus { get; set; }

        /// <summary>
        /// The workload type of this sandbox.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("workloadType")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.NamedSandboxWorkloadTypeJsonConverter))]
        public global::Vercel.NamedSandboxWorkloadType? WorkloadType { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="NamedSandbox" /> class.
        /// </summary>
        /// <param name="createdAt">
        /// The time when the named sandbox was created, in milliseconds since the epoch.<br/>
        /// Example: 1750344501629L
        /// </param>
        /// <param name="currentSessionId">
        /// Current session ID the sandbox is pointing to.
        /// </param>
        /// <param name="expiryNotificationLeadTime">
        /// How long before a session expires, in milliseconds, the `sandbox.session.expiring` webhook is sent. It affects only that webhook. When a deadline is closer than the lead time, the webhook is sent right away: at the start of a session whose timeout is shorter, and after each extension that leaves the deadline within the lead time.<br/>
        /// Example: 60000
        /// </param>
        /// <param name="name">
        /// The unique identifier of the sandbox.<br/>
        /// Example: my-sandbox
        /// </param>
        /// <param name="persistent">
        /// Whether the sandbox persists its state across restarts via automatic snapshots.<br/>
        /// Example: true
        /// </param>
        /// <param name="status">
        /// The status of the current sandbox.<br/>
        /// Example: running
        /// </param>
        /// <param name="statusUpdatedAt">
        /// The time when the sandbox status was last updated, in milliseconds since the epoch.<br/>
        /// Example: 1750344501629L
        /// </param>
        /// <param name="updatedAt">
        /// The time when the named sandbox was last updated, in milliseconds since the epoch.<br/>
        /// Example: 1750344501629L
        /// </param>
        /// <param name="architecture">
        /// CPU architecture of the sandbox. This value does not change.
        /// </param>
        /// <param name="credentials">
        /// The Vercel managed credentials the sandbox has configured. Absent when it has none.<br/>
        /// Example: {"npm":true}
        /// </param>
        /// <param name="currentSnapshotId">
        /// Current snapshot ID that the named sandbox is pointing to.
        /// </param>
        /// <param name="cwd">
        /// The working directory of the sandbox.<br/>
        /// Example: /vercel/sandbox
        /// </param>
        /// <param name="expiresAt">
        /// The time at which the currently running sandbox will time out, in milliseconds since the epoch. Only present while a session is running.<br/>
        /// Example: 1750344801629L
        /// </param>
        /// <param name="failoverRegions">
        /// The regions the sandbox fails over to. Empty when it does not fail over.<br/>
        /// Example: [sfo1, cle1]
        /// </param>
        /// <param name="image">
        /// Owner-qualified, digest-pinned reference of the container image the sandbox was created from ("{team}/{project}/{repository}@{manifestDigest}").<br/>
        /// Example: my-team/my-project/my-repo@sha256:2c4e8f9a1b3d5e7f091a2b3c4d5e6f708192a3b4c5d6e7f8091a2b3c4d5e6f708
        /// </param>
        /// <param name="keepLastSnapshots">
        /// Keep-last snapshot configuration.
        /// </param>
        /// <param name="memory">
        /// Memory allocated in MB.<br/>
        /// Example: 1024
        /// </param>
        /// <param name="mounts">
        /// Key-value pairs of mount path and drive.
        /// </param>
        /// <param name="networkId">
        /// The Connect network id for the target Secure Compute private network.
        /// </param>
        /// <param name="networkPolicy">
        /// Network policy configuration.
        /// </param>
        /// <param name="region">
        /// The region the sandbox is pinned to: the region stored on the sandbox, otherwise the platform default. Where a running session actually landed is reported by `session.region`.<br/>
        /// Example: iad1
        /// </param>
        /// <param name="runtime">
        /// Runtime identifier.<br/>
        /// Example: node22
        /// </param>
        /// <param name="snapshotExpiration">
        /// Default snapshot expiration time in milliseconds. 0 means no expiration.<br/>
        /// Example: 604800000
        /// </param>
        /// <param name="tags">
        /// Key-value tags attached to the named sandbox.<br/>
        /// Example: {"team":"hive","user":"bob"}
        /// </param>
        /// <param name="timeout">
        /// Timeout in milliseconds.<br/>
        /// Example: 300000
        /// </param>
        /// <param name="totalActiveCpuDurationMs">
        /// Cumulative active CPU duration in milliseconds across all sandbox runs.<br/>
        /// Example: 5000
        /// </param>
        /// <param name="totalDurationMs">
        /// Cumulative wall-clock duration in milliseconds across all sandbox runs.<br/>
        /// Example: 60000
        /// </param>
        /// <param name="totalEgressBytes">
        /// Cumulative egress bytes across all sandbox runs.<br/>
        /// Example: 4096
        /// </param>
        /// <param name="totalIngressBytes">
        /// Cumulative ingress bytes across all sandbox runs.<br/>
        /// Example: 2048
        /// </param>
        /// <param name="vcpus">
        /// Number of virtual CPUs allocated.<br/>
        /// Example: 2
        /// </param>
        /// <param name="workloadType">
        /// The workload type of this sandbox.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public NamedSandbox(
            double createdAt,
            string currentSessionId,
            double expiryNotificationLeadTime,
            string name,
            bool persistent,
            global::Vercel.NamedSandboxStatus status,
            double statusUpdatedAt,
            double updatedAt,
            global::Vercel.NamedSandboxArchitecture? architecture,
            global::Vercel.NamedSandboxCredentials? credentials,
            string? currentSnapshotId,
            string? cwd,
            double? expiresAt,
            global::System.Collections.Generic.IList<global::Vercel.NamedSandboxFailoverRegion>? failoverRegions,
            string? image,
            global::Vercel.NamedSandboxKeepLastSnapshots? keepLastSnapshots,
            double? memory,
            global::System.Collections.Generic.Dictionary<string, global::Vercel.NamedSandboxMounts2>? mounts,
            string? networkId,
            global::Vercel.NamedSandboxNetworkPolicy? networkPolicy,
            string? region,
            string? runtime,
            double? snapshotExpiration,
            global::System.Collections.Generic.Dictionary<string, string>? tags,
            double? timeout,
            double? totalActiveCpuDurationMs,
            double? totalDurationMs,
            double? totalEgressBytes,
            double? totalIngressBytes,
            double? vcpus,
            global::Vercel.NamedSandboxWorkloadType? workloadType)
        {
            this.Architecture = architecture;
            this.CreatedAt = createdAt;
            this.Credentials = credentials;
            this.CurrentSessionId = currentSessionId ?? throw new global::System.ArgumentNullException(nameof(currentSessionId));
            this.CurrentSnapshotId = currentSnapshotId;
            this.Cwd = cwd;
            this.ExpiresAt = expiresAt;
            this.ExpiryNotificationLeadTime = expiryNotificationLeadTime;
            this.FailoverRegions = failoverRegions;
            this.Image = image;
            this.KeepLastSnapshots = keepLastSnapshots;
            this.Memory = memory;
            this.Mounts = mounts;
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.NetworkId = networkId;
            this.NetworkPolicy = networkPolicy;
            this.Persistent = persistent;
            this.Region = region;
            this.Runtime = runtime;
            this.SnapshotExpiration = snapshotExpiration;
            this.Status = status;
            this.StatusUpdatedAt = statusUpdatedAt;
            this.Tags = tags;
            this.Timeout = timeout;
            this.TotalActiveCpuDurationMs = totalActiveCpuDurationMs;
            this.TotalDurationMs = totalDurationMs;
            this.TotalEgressBytes = totalEgressBytes;
            this.TotalIngressBytes = totalIngressBytes;
            this.UpdatedAt = updatedAt;
            this.Vcpus = vcpus;
            this.WorkloadType = workloadType;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NamedSandbox" /> class.
        /// </summary>
        public NamedSandbox()
        {
        }

    }
}