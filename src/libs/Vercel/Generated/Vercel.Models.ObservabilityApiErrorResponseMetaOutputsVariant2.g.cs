
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ObservabilityApiErrorResponseMetaOutputsVariant2
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("kind")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.ObservabilityApiErrorResponseMetaOutputsVariant2KindJsonConverter))]
        public global::Vercel.ObservabilityApiErrorResponseMetaOutputsVariant2Kind Kind { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("dependsOn")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> DependsOn { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ObservabilityApiErrorResponseMetaOutputsVariant2" /> class.
        /// </summary>
        /// <param name="dependsOn"></param>
        /// <param name="kind"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ObservabilityApiErrorResponseMetaOutputsVariant2(
            global::System.Collections.Generic.IList<string> dependsOn,
            global::Vercel.ObservabilityApiErrorResponseMetaOutputsVariant2Kind kind)
        {
            this.Kind = kind;
            this.DependsOn = dependsOn ?? throw new global::System.ArgumentNullException(nameof(dependsOn));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ObservabilityApiErrorResponseMetaOutputsVariant2" /> class.
        /// </summary>
        public ObservabilityApiErrorResponseMetaOutputsVariant2()
        {
        }

    }
}