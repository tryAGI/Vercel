
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Domain and CIDR allow and deny lists.
    /// </summary>
    public sealed partial class PerimeterPolicyVariant3
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("user")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vercel.PerimeterPolicyVariant3User User { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PerimeterPolicyVariant3" /> class.
        /// </summary>
        /// <param name="user"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PerimeterPolicyVariant3(
            global::Vercel.PerimeterPolicyVariant3User user)
        {
            this.User = user ?? throw new global::System.ArgumentNullException(nameof(user));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PerimeterPolicyVariant3" /> class.
        /// </summary>
        public PerimeterPolicyVariant3()
        {
        }

    }
}