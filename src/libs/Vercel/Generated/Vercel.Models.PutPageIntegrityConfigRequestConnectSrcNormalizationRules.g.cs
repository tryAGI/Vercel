
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class PutPageIntegrityConfigRequestConnectSrcNormalizationRules
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("userRules")]
        public global::System.Collections.Generic.IList<global::Vercel.PutPageIntegrityConfigRequestConnectSrcNormalizationRulesUserRule>? UserRules { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("disabledDefaults")]
        public global::System.Collections.Generic.IList<string>? DisabledDefaults { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PutPageIntegrityConfigRequestConnectSrcNormalizationRules" /> class.
        /// </summary>
        /// <param name="userRules"></param>
        /// <param name="disabledDefaults"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PutPageIntegrityConfigRequestConnectSrcNormalizationRules(
            global::System.Collections.Generic.IList<global::Vercel.PutPageIntegrityConfigRequestConnectSrcNormalizationRulesUserRule>? userRules,
            global::System.Collections.Generic.IList<string>? disabledDefaults)
        {
            this.UserRules = userRules;
            this.DisabledDefaults = disabledDefaults;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PutPageIntegrityConfigRequestConnectSrcNormalizationRules" /> class.
        /// </summary>
        public PutPageIntegrityConfigRequestConnectSrcNormalizationRules()
        {
        }

    }
}