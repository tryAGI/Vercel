
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AutoSDKShared78d35d5d310adfce
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("trustedSources")]
        public global::Vercel.AutoSDKShared94938587734e5f57? TrustedSources { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoSDKShared78d35d5d310adfce" /> class.
        /// </summary>
        /// <param name="trustedSources"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AutoSDKShared78d35d5d310adfce(
            global::Vercel.AutoSDKShared94938587734e5f57? trustedSources)
        {
            this.TrustedSources = trustedSources;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoSDKShared78d35d5d310adfce" /> class.
        /// </summary>
        public AutoSDKShared78d35d5d310adfce()
        {
        }

    }
}