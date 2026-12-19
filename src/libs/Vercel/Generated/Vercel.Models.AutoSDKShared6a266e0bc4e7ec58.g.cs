
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Add a custom rule
    /// </summary>
    public sealed partial class AutoSDKShared6a266e0bc4e7ec58
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("action")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.AutoSDKShared6a266e0bc4e7ec58ActionJsonConverter))]
        public global::Vercel.AutoSDKShared6a266e0bc4e7ec58Action Action { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.AutoSDKShared6a266e0bc4e7ec58IdJsonConverter))]
        public global::Vercel.AutoSDKShared6a266e0bc4e7ec58Id? Id { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("value")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vercel.AutoSDKSharedae1c8a887330d89d Value { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoSDKShared6a266e0bc4e7ec58" /> class.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="action"></param>
        /// <param name="id"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AutoSDKShared6a266e0bc4e7ec58(
            global::Vercel.AutoSDKSharedae1c8a887330d89d value,
            global::Vercel.AutoSDKShared6a266e0bc4e7ec58Action action,
            global::Vercel.AutoSDKShared6a266e0bc4e7ec58Id? id)
        {
            this.Action = action;
            this.Id = id;
            this.Value = value ?? throw new global::System.ArgumentNullException(nameof(value));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoSDKShared6a266e0bc4e7ec58" /> class.
        /// </summary>
        public AutoSDKShared6a266e0bc4e7ec58()
        {
        }

    }
}