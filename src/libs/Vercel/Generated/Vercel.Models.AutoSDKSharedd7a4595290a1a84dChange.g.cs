
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AutoSDKSharedd7a4595290a1a84dChange
    {
        /// <summary>
        /// Who made the change. Unset on changes recorded without a creator.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("creator")]
        public global::Vercel.AutoSDKSharedd7a4595290a1a84dChangeCreator? Creator { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoSDKSharedd7a4595290a1a84dChange" /> class.
        /// </summary>
        /// <param name="creator">
        /// Who made the change. Unset on changes recorded without a creator.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AutoSDKSharedd7a4595290a1a84dChange(
            global::Vercel.AutoSDKSharedd7a4595290a1a84dChangeCreator? creator)
        {
            this.Creator = creator;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoSDKSharedd7a4595290a1a84dChange" /> class.
        /// </summary>
        public AutoSDKSharedd7a4595290a1a84dChange()
        {
        }

    }
}