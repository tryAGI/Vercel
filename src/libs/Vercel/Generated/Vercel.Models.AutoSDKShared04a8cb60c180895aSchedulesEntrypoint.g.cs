
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Set when this build serves JavaScript or TypeScript schedules: the `files` its entrypoint names, relative to its root. A file's default export runs its firings, and its `export const config` sets its schedule.
    /// </summary>
    public sealed partial class AutoSDKShared04a8cb60c180895aSchedulesEntrypoint
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("files")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> Files { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoSDKShared04a8cb60c180895aSchedulesEntrypoint" /> class.
        /// </summary>
        /// <param name="files"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AutoSDKShared04a8cb60c180895aSchedulesEntrypoint(
            global::System.Collections.Generic.IList<string> files)
        {
            this.Files = files ?? throw new global::System.ArgumentNullException(nameof(files));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoSDKShared04a8cb60c180895aSchedulesEntrypoint" /> class.
        /// </summary>
        public AutoSDKShared04a8cb60c180895aSchedulesEntrypoint()
        {
        }

    }
}