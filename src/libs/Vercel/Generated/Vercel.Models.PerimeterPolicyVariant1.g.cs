
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Blocks all egress.
    /// </summary>
    public sealed partial class PerimeterPolicyVariant1
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("denied")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required object Denied { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PerimeterPolicyVariant1" /> class.
        /// </summary>
        /// <param name="denied"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PerimeterPolicyVariant1(
            object denied)
        {
            this.Denied = denied ?? throw new global::System.ArgumentNullException(nameof(denied));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PerimeterPolicyVariant1" /> class.
        /// </summary>
        public PerimeterPolicyVariant1()
        {
        }

    }
}