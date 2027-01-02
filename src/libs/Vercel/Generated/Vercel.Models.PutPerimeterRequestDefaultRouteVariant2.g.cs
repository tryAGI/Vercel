
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class PutPerimeterRequestDefaultRouteVariant2
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("secureCompute")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vercel.PutPerimeterRequestDefaultRouteVariant2SecureCompute SecureCompute { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PutPerimeterRequestDefaultRouteVariant2" /> class.
        /// </summary>
        /// <param name="secureCompute"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PutPerimeterRequestDefaultRouteVariant2(
            global::Vercel.PutPerimeterRequestDefaultRouteVariant2SecureCompute secureCompute)
        {
            this.SecureCompute = secureCompute ?? throw new global::System.ArgumentNullException(nameof(secureCompute));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PutPerimeterRequestDefaultRouteVariant2" /> class.
        /// </summary>
        public PutPerimeterRequestDefaultRouteVariant2()
        {
        }

    }
}