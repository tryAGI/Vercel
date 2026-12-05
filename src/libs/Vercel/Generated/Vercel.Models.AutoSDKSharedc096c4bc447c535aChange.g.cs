
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AutoSDKSharedc096c4bc447c535aChange
    {
        /// <summary>
        /// Who made the change. Unset on changes recorded without a creator.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("creator")]
        public global::Vercel.AutoSDKSharedc096c4bc447c535aChangeCreator? Creator { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoSDKSharedc096c4bc447c535aChange" /> class.
        /// </summary>
        /// <param name="creator">
        /// Who made the change. Unset on changes recorded without a creator.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AutoSDKSharedc096c4bc447c535aChange(
            global::Vercel.AutoSDKSharedc096c4bc447c535aChangeCreator? creator)
        {
            this.Creator = creator;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoSDKSharedc096c4bc447c535aChange" /> class.
        /// </summary>
        public AutoSDKSharedc096c4bc447c535aChange()
        {
        }

    }
}