
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class GetDriveFsCapabilitiesResponse
    {
        /// <summary>
        /// What the filesystem API supports for a drive at a ref.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("capabilities")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vercel.DriveFsCapabilities Capabilities { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetDriveFsCapabilitiesResponse" /> class.
        /// </summary>
        /// <param name="capabilities">
        /// What the filesystem API supports for a drive at a ref.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetDriveFsCapabilitiesResponse(
            global::Vercel.DriveFsCapabilities capabilities)
        {
            this.Capabilities = capabilities ?? throw new global::System.ArgumentNullException(nameof(capabilities));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetDriveFsCapabilitiesResponse" /> class.
        /// </summary>
        public GetDriveFsCapabilitiesResponse()
        {
        }

    }
}