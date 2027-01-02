
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Deprecated alias of `triggers`.
    /// </summary>
    public sealed partial class AutoSDKSharedc6a0fd6bc571e364Variant3
    {
        /// <summary>
        /// Event type - must be "schedule/v1beta" (REQUIRED)
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.AutoSDKSharedc6a0fd6bc571e364Variant3TypeJsonConverter))]
        public global::Vercel.AutoSDKSharedc6a0fd6bc571e364Variant3Type Type { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoSDKSharedc6a0fd6bc571e364Variant3" /> class.
        /// </summary>
        /// <param name="type">
        /// Event type - must be "schedule/v1beta" (REQUIRED)
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AutoSDKSharedc6a0fd6bc571e364Variant3(
            global::Vercel.AutoSDKSharedc6a0fd6bc571e364Variant3Type type)
        {
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoSDKSharedc6a0fd6bc571e364Variant3" /> class.
        /// </summary>
        public AutoSDKSharedc6a0fd6bc571e364Variant3()
        {
        }

    }
}