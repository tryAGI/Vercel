
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Metadata for one entry on a drive. A symlink is described itself, not its target.
    /// </summary>
    public sealed partial class DriveFsStat
    {
        /// <summary>
        /// Target of a symlink, as stored.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("linkTarget")]
        public string? LinkTarget { get; set; }

        /// <summary>
        /// Permission bits. 420 is octal 644.<br/>
        /// Example: 420
        /// </summary>
        /// <example>420</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("mode")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double Mode { get; set; }

        /// <summary>
        /// Last modification, in milliseconds since the epoch.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("mtime")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double Mtime { get; set; }

        /// <summary>
        /// Absolute from the root of the drive.<br/>
        /// Example: /data/report.csv
        /// </summary>
        /// <example>/data/report.csv</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("path")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Path { get; set; }

        /// <summary>
        /// Size in bytes.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("size")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double Size { get; set; }

        /// <summary>
        /// `other` is a device, socket or pipe.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.DriveFsStatTypeJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vercel.DriveFsStatType Type { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="DriveFsStat" /> class.
        /// </summary>
        /// <param name="mode">
        /// Permission bits. 420 is octal 644.<br/>
        /// Example: 420
        /// </param>
        /// <param name="mtime">
        /// Last modification, in milliseconds since the epoch.
        /// </param>
        /// <param name="path">
        /// Absolute from the root of the drive.<br/>
        /// Example: /data/report.csv
        /// </param>
        /// <param name="size">
        /// Size in bytes.
        /// </param>
        /// <param name="type">
        /// `other` is a device, socket or pipe.
        /// </param>
        /// <param name="linkTarget">
        /// Target of a symlink, as stored.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public DriveFsStat(
            double mode,
            double mtime,
            string path,
            double size,
            global::Vercel.DriveFsStatType type,
            string? linkTarget)
        {
            this.LinkTarget = linkTarget;
            this.Mode = mode;
            this.Mtime = mtime;
            this.Path = path ?? throw new global::System.ArgumentNullException(nameof(path));
            this.Size = size;
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DriveFsStat" /> class.
        /// </summary>
        public DriveFsStat()
        {
        }

    }
}