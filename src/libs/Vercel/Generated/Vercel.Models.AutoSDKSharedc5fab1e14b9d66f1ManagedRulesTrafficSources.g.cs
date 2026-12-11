
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AutoSDKSharedc5fab1e14b9d66f1ManagedRulesTrafficSources
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("action")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.AutoSDKSharedc5fab1e14b9d66f1ManagedRulesTrafficSourcesActionJsonConverter))]
        public global::Vercel.AutoSDKSharedc5fab1e14b9d66f1ManagedRulesTrafficSourcesAction? Action { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("active")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool Active { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoSDKSharedc5fab1e14b9d66f1ManagedRulesTrafficSources" /> class.
        /// </summary>
        /// <param name="active"></param>
        /// <param name="action"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AutoSDKSharedc5fab1e14b9d66f1ManagedRulesTrafficSources(
            bool active,
            global::Vercel.AutoSDKSharedc5fab1e14b9d66f1ManagedRulesTrafficSourcesAction? action)
        {
            this.Action = action;
            this.Active = active;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoSDKSharedc5fab1e14b9d66f1ManagedRulesTrafficSources" /> class.
        /// </summary>
        public AutoSDKSharedc5fab1e14b9d66f1ManagedRulesTrafficSources()
        {
        }

    }
}