
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class PutPerimeterRequestRoute
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("match")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vercel.PutPerimeterRequestRouteMatch Match { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("useDefault")]
        public global::Vercel.PutPerimeterRequestRouteUseDefault? UseDefault { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("route")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.OneOfJsonConverter<global::Vercel.PutPerimeterRequestRouteRouteVariant1, global::Vercel.PutPerimeterRequestRouteRouteVariant2>))]
        public global::Vercel.OneOf<global::Vercel.PutPerimeterRequestRouteRouteVariant1, global::Vercel.PutPerimeterRequestRouteRouteVariant2>? Route { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PutPerimeterRequestRoute" /> class.
        /// </summary>
        /// <param name="match"></param>
        /// <param name="useDefault"></param>
        /// <param name="route"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PutPerimeterRequestRoute(
            global::Vercel.PutPerimeterRequestRouteMatch match,
            global::Vercel.PutPerimeterRequestRouteUseDefault? useDefault,
            global::Vercel.OneOf<global::Vercel.PutPerimeterRequestRouteRouteVariant1, global::Vercel.PutPerimeterRequestRouteRouteVariant2>? route)
        {
            this.Match = match ?? throw new global::System.ArgumentNullException(nameof(match));
            this.UseDefault = useDefault;
            this.Route = route;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PutPerimeterRequestRoute" /> class.
        /// </summary>
        public PutPerimeterRequestRoute()
        {
        }

    }
}