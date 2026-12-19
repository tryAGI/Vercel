
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class GetDriveFsStatResponse
    {
        /// <summary>
        /// Metadata for one entry on a drive. A symlink is described itself, not its target.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("stat")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vercel.DriveFsStat Stat { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetDriveFsStatResponse" /> class.
        /// </summary>
        /// <param name="stat">
        /// Metadata for one entry on a drive. A symlink is described itself, not its target.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetDriveFsStatResponse(
            global::Vercel.DriveFsStat stat)
        {
            this.Stat = stat ?? throw new global::System.ArgumentNullException(nameof(stat));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetDriveFsStatResponse" /> class.
        /// </summary>
        public GetDriveFsStatResponse()
        {
        }

    }
}