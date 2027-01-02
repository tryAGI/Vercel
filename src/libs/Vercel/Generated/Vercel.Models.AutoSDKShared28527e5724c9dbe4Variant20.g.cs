
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Toggle bot ID
    /// </summary>
    public sealed partial class AutoSDKShared28527e5724c9dbe4Variant20
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("action")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.AutoSDKShared28527e5724c9dbe4Variant20ActionJsonConverter))]
        public global::Vercel.AutoSDKShared28527e5724c9dbe4Variant20Action Action { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.AutoSDKShared28527e5724c9dbe4Variant20IdJsonConverter))]
        public global::Vercel.AutoSDKShared28527e5724c9dbe4Variant20Id? Id { get; set; }

        /// <summary>
        /// Set to true for Deep Analysis (requires Pro or Enterprise) or false for Basic BotID (available on all plans).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("value")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool Value { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoSDKShared28527e5724c9dbe4Variant20" /> class.
        /// </summary>
        /// <param name="value">
        /// Set to true for Deep Analysis (requires Pro or Enterprise) or false for Basic BotID (available on all plans).
        /// </param>
        /// <param name="action"></param>
        /// <param name="id"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AutoSDKShared28527e5724c9dbe4Variant20(
            bool value,
            global::Vercel.AutoSDKShared28527e5724c9dbe4Variant20Action action,
            global::Vercel.AutoSDKShared28527e5724c9dbe4Variant20Id? id)
        {
            this.Action = action;
            this.Id = id;
            this.Value = value;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoSDKShared28527e5724c9dbe4Variant20" /> class.
        /// </summary>
        public AutoSDKShared28527e5724c9dbe4Variant20()
        {
        }

    }
}