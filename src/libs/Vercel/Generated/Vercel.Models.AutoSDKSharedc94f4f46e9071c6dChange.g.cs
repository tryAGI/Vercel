
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AutoSDKSharedc94f4f46e9071c6dChange
    {
        /// <summary>
        /// Who made the change. Unset on changes recorded without a creator.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("creator")]
        public global::Vercel.AutoSDKSharedc94f4f46e9071c6dChangeCreator? Creator { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoSDKSharedc94f4f46e9071c6dChange" /> class.
        /// </summary>
        /// <param name="creator">
        /// Who made the change. Unset on changes recorded without a creator.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AutoSDKSharedc94f4f46e9071c6dChange(
            global::Vercel.AutoSDKSharedc94f4f46e9071c6dChangeCreator? creator)
        {
            this.Creator = creator;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoSDKSharedc94f4f46e9071c6dChange" /> class.
        /// </summary>
        public AutoSDKSharedc94f4f46e9071c6dChange()
        {
        }

    }
}