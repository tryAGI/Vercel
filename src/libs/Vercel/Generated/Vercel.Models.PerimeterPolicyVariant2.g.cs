
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Allows public internet egress, optionally narrowed by allowlists.
    /// </summary>
    public sealed partial class PerimeterPolicyVariant2
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("internet")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vercel.PerimeterPolicyVariant2Internet Internet { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PerimeterPolicyVariant2" /> class.
        /// </summary>
        /// <param name="internet"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PerimeterPolicyVariant2(
            global::Vercel.PerimeterPolicyVariant2Internet internet)
        {
            this.Internet = internet ?? throw new global::System.ArgumentNullException(nameof(internet));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PerimeterPolicyVariant2" /> class.
        /// </summary>
        public PerimeterPolicyVariant2()
        {
        }

    }
}