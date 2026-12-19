
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CreatePerimeterRequestDefaultRouteVariant1
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("directInternet")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vercel.CreatePerimeterRequestDefaultRouteVariant1DirectInternet DirectInternet { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreatePerimeterRequestDefaultRouteVariant1" /> class.
        /// </summary>
        /// <param name="directInternet"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreatePerimeterRequestDefaultRouteVariant1(
            global::Vercel.CreatePerimeterRequestDefaultRouteVariant1DirectInternet directInternet)
        {
            this.DirectInternet = directInternet ?? throw new global::System.ArgumentNullException(nameof(directInternet));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreatePerimeterRequestDefaultRouteVariant1" /> class.
        /// </summary>
        public CreatePerimeterRequestDefaultRouteVariant1()
        {
        }

    }
}