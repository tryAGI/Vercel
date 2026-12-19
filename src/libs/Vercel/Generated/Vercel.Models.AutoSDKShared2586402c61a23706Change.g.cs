
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AutoSDKShared2586402c61a23706Change
    {
        /// <summary>
        /// Who made the change. Unset on changes recorded without a creator.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("creator")]
        public global::Vercel.AutoSDKShared2586402c61a23706ChangeCreator? Creator { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoSDKShared2586402c61a23706Change" /> class.
        /// </summary>
        /// <param name="creator">
        /// Who made the change. Unset on changes recorded without a creator.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AutoSDKShared2586402c61a23706Change(
            global::Vercel.AutoSDKShared2586402c61a23706ChangeCreator? creator)
        {
            this.Creator = creator;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoSDKShared2586402c61a23706Change" /> class.
        /// </summary>
        public AutoSDKShared2586402c61a23706Change()
        {
        }

    }
}