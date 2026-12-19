
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class PutTeamFirewallConfigResponse
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("active")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vercel.AutoSDKSharedd7a4595290a1a84d Active { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PutTeamFirewallConfigResponse" /> class.
        /// </summary>
        /// <param name="active"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PutTeamFirewallConfigResponse(
            global::Vercel.AutoSDKSharedd7a4595290a1a84d active)
        {
            this.Active = active ?? throw new global::System.ArgumentNullException(nameof(active));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PutTeamFirewallConfigResponse" /> class.
        /// </summary>
        public PutTeamFirewallConfigResponse()
        {
        }

    }
}