
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Clear log headers configuration
    /// </summary>
    public sealed partial class AutoSDKShared28527e5724c9dbe4Variant21
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("action")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.AutoSDKShared28527e5724c9dbe4Variant21ActionJsonConverter))]
        public global::Vercel.AutoSDKShared28527e5724c9dbe4Variant21Action Action { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.AutoSDKShared28527e5724c9dbe4Variant21IdJsonConverter))]
        public global::Vercel.AutoSDKShared28527e5724c9dbe4Variant21Id? Id { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("value")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.AutoSDKShared28527e5724c9dbe4Variant21ValueJsonConverter))]
        public global::Vercel.AutoSDKShared28527e5724c9dbe4Variant21Value? Value { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoSDKShared28527e5724c9dbe4Variant21" /> class.
        /// </summary>
        /// <param name="action"></param>
        /// <param name="id"></param>
        /// <param name="value"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AutoSDKShared28527e5724c9dbe4Variant21(
            global::Vercel.AutoSDKShared28527e5724c9dbe4Variant21Action action,
            global::Vercel.AutoSDKShared28527e5724c9dbe4Variant21Id? id,
            global::Vercel.AutoSDKShared28527e5724c9dbe4Variant21Value? value)
        {
            this.Action = action;
            this.Id = id;
            this.Value = value;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoSDKShared28527e5724c9dbe4Variant21" /> class.
        /// </summary>
        public AutoSDKShared28527e5724c9dbe4Variant21()
        {
        }

    }
}