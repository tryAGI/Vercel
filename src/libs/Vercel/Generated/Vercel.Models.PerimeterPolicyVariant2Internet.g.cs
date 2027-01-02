
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class PerimeterPolicyVariant2Internet
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("allowedCidrs")]
        public global::System.Collections.Generic.IList<string>? AllowedCidrs { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("allowedDomains")]
        public global::System.Collections.Generic.IList<string>? AllowedDomains { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("deniedCidrs")]
        public global::System.Collections.Generic.IList<string>? DeniedCidrs { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PerimeterPolicyVariant2Internet" /> class.
        /// </summary>
        /// <param name="allowedCidrs"></param>
        /// <param name="allowedDomains"></param>
        /// <param name="deniedCidrs"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PerimeterPolicyVariant2Internet(
            global::System.Collections.Generic.IList<string>? allowedCidrs,
            global::System.Collections.Generic.IList<string>? allowedDomains,
            global::System.Collections.Generic.IList<string>? deniedCidrs)
        {
            this.AllowedCidrs = allowedCidrs;
            this.AllowedDomains = allowedDomains;
            this.DeniedCidrs = deniedCidrs;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PerimeterPolicyVariant2Internet" /> class.
        /// </summary>
        public PerimeterPolicyVariant2Internet()
        {
        }

    }
}