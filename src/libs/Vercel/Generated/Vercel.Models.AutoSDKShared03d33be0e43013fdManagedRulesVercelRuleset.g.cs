
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AutoSDKShared03d33be0e43013fdManagedRulesVercelRuleset
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("action")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.AutoSDKShared03d33be0e43013fdManagedRulesVercelRulesetActionJsonConverter))]
        public global::Vercel.AutoSDKShared03d33be0e43013fdManagedRulesVercelRulesetAction? Action { get; set; }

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
        /// Initializes a new instance of the <see cref="AutoSDKShared03d33be0e43013fdManagedRulesVercelRuleset" /> class.
        /// </summary>
        /// <param name="active"></param>
        /// <param name="action"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AutoSDKShared03d33be0e43013fdManagedRulesVercelRuleset(
            bool active,
            global::Vercel.AutoSDKShared03d33be0e43013fdManagedRulesVercelRulesetAction? action)
        {
            this.Action = action;
            this.Active = active;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoSDKShared03d33be0e43013fdManagedRulesVercelRuleset" /> class.
        /// </summary>
        public AutoSDKShared03d33be0e43013fdManagedRulesVercelRuleset()
        {
        }

    }
}