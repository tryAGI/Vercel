
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AutoSDKShared81b28f40f77f376cChange
    {
        /// <summary>
        /// Who made the change. Unset on changes recorded without a creator.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("creator")]
        public global::Vercel.AutoSDKShared81b28f40f77f376cChangeCreator? Creator { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoSDKShared81b28f40f77f376cChange" /> class.
        /// </summary>
        /// <param name="creator">
        /// Who made the change. Unset on changes recorded without a creator.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AutoSDKShared81b28f40f77f376cChange(
            global::Vercel.AutoSDKShared81b28f40f77f376cChangeCreator? creator)
        {
            this.Creator = creator;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoSDKShared81b28f40f77f376cChange" /> class.
        /// </summary>
        public AutoSDKShared81b28f40f77f376cChange()
        {
        }

    }
}