
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Remove a named condition
    /// </summary>
    public sealed partial class AutoSDKShared28527e5724c9dbe4Variant7
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("action")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.AutoSDKShared28527e5724c9dbe4Variant7ActionJsonConverter))]
        public global::Vercel.AutoSDKShared28527e5724c9dbe4Variant7Action Action { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("value")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.AutoSDKShared28527e5724c9dbe4Variant7ValueJsonConverter))]
        public global::Vercel.AutoSDKShared28527e5724c9dbe4Variant7Value? Value { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoSDKShared28527e5724c9dbe4Variant7" /> class.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="action"></param>
        /// <param name="value"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AutoSDKShared28527e5724c9dbe4Variant7(
            string id,
            global::Vercel.AutoSDKShared28527e5724c9dbe4Variant7Action action,
            global::Vercel.AutoSDKShared28527e5724c9dbe4Variant7Value? value)
        {
            this.Action = action;
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.Value = value;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoSDKShared28527e5724c9dbe4Variant7" /> class.
        /// </summary>
        public AutoSDKShared28527e5724c9dbe4Variant7()
        {
        }

    }
}