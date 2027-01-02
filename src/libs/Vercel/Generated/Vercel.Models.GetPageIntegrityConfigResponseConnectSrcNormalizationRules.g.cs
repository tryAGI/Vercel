
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class GetPageIntegrityConfigResponseConnectSrcNormalizationRules
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("defaults")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Vercel.GetPageIntegrityConfigResponseConnectSrcNormalizationRulesDefault> Defaults { get; set; }

        /// <summary>
        /// Ids of the disabled defaults — duplicated from `defaults[].disabled` so a read-modify-write client can lift `{ userRules, disabledDefaults }` straight out of the GET response and PUT it back without reshaping.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("disabledDefaults")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> DisabledDefaults { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("userRules")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Vercel.GetPageIntegrityConfigResponseConnectSrcNormalizationRulesUserRule> UserRules { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetPageIntegrityConfigResponseConnectSrcNormalizationRules" /> class.
        /// </summary>
        /// <param name="defaults"></param>
        /// <param name="disabledDefaults">
        /// Ids of the disabled defaults — duplicated from `defaults[].disabled` so a read-modify-write client can lift `{ userRules, disabledDefaults }` straight out of the GET response and PUT it back without reshaping.
        /// </param>
        /// <param name="userRules"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetPageIntegrityConfigResponseConnectSrcNormalizationRules(
            global::System.Collections.Generic.IList<global::Vercel.GetPageIntegrityConfigResponseConnectSrcNormalizationRulesDefault> defaults,
            global::System.Collections.Generic.IList<string> disabledDefaults,
            global::System.Collections.Generic.IList<global::Vercel.GetPageIntegrityConfigResponseConnectSrcNormalizationRulesUserRule> userRules)
        {
            this.Defaults = defaults ?? throw new global::System.ArgumentNullException(nameof(defaults));
            this.DisabledDefaults = disabledDefaults ?? throw new global::System.ArgumentNullException(nameof(disabledDefaults));
            this.UserRules = userRules ?? throw new global::System.ArgumentNullException(nameof(userRules));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetPageIntegrityConfigResponseConnectSrcNormalizationRules" /> class.
        /// </summary>
        public GetPageIntegrityConfigResponseConnectSrcNormalizationRules()
        {
        }

    }
}