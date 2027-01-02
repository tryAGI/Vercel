
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Update a managed rule group
    /// </summary>
    public sealed partial class AutoSDKShared28527e5724c9dbe4Variant19
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("action")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.AutoSDKShared28527e5724c9dbe4Variant19ActionJsonConverter))]
        public global::Vercel.AutoSDKShared28527e5724c9dbe4Variant19Action Action { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.AutoSDKShared28527e5724c9dbe4Variant19IdJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vercel.AutoSDKShared28527e5724c9dbe4Variant19Id Id { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("value")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.Dictionary<string, global::Vercel.AutoSDKShared28527e5724c9dbe4Variant19Value2> Value { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoSDKShared28527e5724c9dbe4Variant19" /> class.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="value"></param>
        /// <param name="action"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AutoSDKShared28527e5724c9dbe4Variant19(
            global::Vercel.AutoSDKShared28527e5724c9dbe4Variant19Id id,
            global::System.Collections.Generic.Dictionary<string, global::Vercel.AutoSDKShared28527e5724c9dbe4Variant19Value2> value,
            global::Vercel.AutoSDKShared28527e5724c9dbe4Variant19Action action)
        {
            this.Action = action;
            this.Id = id;
            this.Value = value ?? throw new global::System.ArgumentNullException(nameof(value));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoSDKShared28527e5724c9dbe4Variant19" /> class.
        /// </summary>
        public AutoSDKShared28527e5724c9dbe4Variant19()
        {
        }

    }
}