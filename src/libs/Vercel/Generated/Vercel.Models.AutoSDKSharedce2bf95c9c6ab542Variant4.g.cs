
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AutoSDKSharedce2bf95c9c6ab542Variant4
    {
        /// <summary>
        /// Event type - must be "queue/v1" (REQUIRED)
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.AutoSDKSharedce2bf95c9c6ab542Variant4TypeJsonConverter))]
        public global::Vercel.AutoSDKSharedce2bf95c9c6ab542Variant4Type Type { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoSDKSharedce2bf95c9c6ab542Variant4" /> class.
        /// </summary>
        /// <param name="type">
        /// Event type - must be "queue/v1" (REQUIRED)
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AutoSDKSharedce2bf95c9c6ab542Variant4(
            global::Vercel.AutoSDKSharedce2bf95c9c6ab542Variant4Type type)
        {
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoSDKSharedce2bf95c9c6ab542Variant4" /> class.
        /// </summary>
        public AutoSDKSharedce2bf95c9c6ab542Variant4()
        {
        }

    }
}