
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AutoSDKShared0c7df64a7057fe00ExperimentalTriggerVariant3
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.AutoSDKShared0c7df64a7057fe00ExperimentalTriggerVariant3TypeJsonConverter))]
        public global::Vercel.AutoSDKShared0c7df64a7057fe00ExperimentalTriggerVariant3Type Type { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoSDKShared0c7df64a7057fe00ExperimentalTriggerVariant3" /> class.
        /// </summary>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AutoSDKShared0c7df64a7057fe00ExperimentalTriggerVariant3(
            global::Vercel.AutoSDKShared0c7df64a7057fe00ExperimentalTriggerVariant3Type type)
        {
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoSDKShared0c7df64a7057fe00ExperimentalTriggerVariant3" /> class.
        /// </summary>
        public AutoSDKShared0c7df64a7057fe00ExperimentalTriggerVariant3()
        {
        }

    }
}