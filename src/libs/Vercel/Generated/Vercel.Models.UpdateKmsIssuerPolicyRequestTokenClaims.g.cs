
#nullable enable

namespace Vercel
{
    /// <summary>
    /// The claims that KMS should include in signed JWTs for this policy, at most 16 KiB as JSON. Pass null to remove them.
    /// </summary>
    public sealed partial class UpdateKmsIssuerPolicyRequestTokenClaims
    {

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

    }
}