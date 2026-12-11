
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CreatePerimeterRequestRoute
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("match")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vercel.CreatePerimeterRequestRouteMatch Match { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("useDefault")]
        public global::Vercel.CreatePerimeterRequestRouteUseDefault? UseDefault { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("route")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.OneOfJsonConverter<global::Vercel.CreatePerimeterRequestRouteRouteVariant1, global::Vercel.CreatePerimeterRequestRouteRouteVariant2>))]
        public global::Vercel.OneOf<global::Vercel.CreatePerimeterRequestRouteRouteVariant1, global::Vercel.CreatePerimeterRequestRouteRouteVariant2>? Route { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreatePerimeterRequestRoute" /> class.
        /// </summary>
        /// <param name="match"></param>
        /// <param name="useDefault"></param>
        /// <param name="route"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreatePerimeterRequestRoute(
            global::Vercel.CreatePerimeterRequestRouteMatch match,
            global::Vercel.CreatePerimeterRequestRouteUseDefault? useDefault,
            global::Vercel.OneOf<global::Vercel.CreatePerimeterRequestRouteRouteVariant1, global::Vercel.CreatePerimeterRequestRouteRouteVariant2>? route)
        {
            this.Match = match ?? throw new global::System.ArgumentNullException(nameof(match));
            this.UseDefault = useDefault;
            this.Route = route;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreatePerimeterRequestRoute" /> class.
        /// </summary>
        public CreatePerimeterRequestRoute()
        {
        }

    }
}