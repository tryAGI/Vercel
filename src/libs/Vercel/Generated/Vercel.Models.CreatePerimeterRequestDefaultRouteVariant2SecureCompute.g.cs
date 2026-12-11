
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CreatePerimeterRequestDefaultRouteVariant2SecureCompute
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("networks")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Vercel.CreatePerimeterRequestDefaultRouteVariant2SecureComputeNetwork> Networks { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreatePerimeterRequestDefaultRouteVariant2SecureCompute" /> class.
        /// </summary>
        /// <param name="networks"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreatePerimeterRequestDefaultRouteVariant2SecureCompute(
            global::System.Collections.Generic.IList<global::Vercel.CreatePerimeterRequestDefaultRouteVariant2SecureComputeNetwork> networks)
        {
            this.Networks = networks ?? throw new global::System.ArgumentNullException(nameof(networks));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreatePerimeterRequestDefaultRouteVariant2SecureCompute" /> class.
        /// </summary>
        public CreatePerimeterRequestDefaultRouteVariant2SecureCompute()
        {
        }

    }
}