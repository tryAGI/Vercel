
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CreatePerimeterRequest
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("metadata")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vercel.CreatePerimeterRequestMetadata Metadata { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("policy")]
        public object? Policy { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("authorizedWorkloads")]
        public global::System.Collections.Generic.IList<global::Vercel.CreatePerimeterRequestAuthorizedWorkload>? AuthorizedWorkloads { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("defaultRoute")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.OneOfJsonConverter<global::Vercel.CreatePerimeterRequestDefaultRouteVariant1, global::Vercel.CreatePerimeterRequestDefaultRouteVariant2>))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vercel.OneOf<global::Vercel.CreatePerimeterRequestDefaultRouteVariant1, global::Vercel.CreatePerimeterRequestDefaultRouteVariant2> DefaultRoute { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("routes")]
        public global::System.Collections.Generic.IList<global::Vercel.CreatePerimeterRequestRoute>? Routes { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreatePerimeterRequest" /> class.
        /// </summary>
        /// <param name="metadata"></param>
        /// <param name="defaultRoute"></param>
        /// <param name="policy"></param>
        /// <param name="authorizedWorkloads"></param>
        /// <param name="routes"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreatePerimeterRequest(
            global::Vercel.CreatePerimeterRequestMetadata metadata,
            global::Vercel.OneOf<global::Vercel.CreatePerimeterRequestDefaultRouteVariant1, global::Vercel.CreatePerimeterRequestDefaultRouteVariant2> defaultRoute,
            object? policy,
            global::System.Collections.Generic.IList<global::Vercel.CreatePerimeterRequestAuthorizedWorkload>? authorizedWorkloads,
            global::System.Collections.Generic.IList<global::Vercel.CreatePerimeterRequestRoute>? routes)
        {
            this.Metadata = metadata ?? throw new global::System.ArgumentNullException(nameof(metadata));
            this.Policy = policy;
            this.AuthorizedWorkloads = authorizedWorkloads;
            this.DefaultRoute = defaultRoute;
            this.Routes = routes;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreatePerimeterRequest" /> class.
        /// </summary>
        public CreatePerimeterRequest()
        {
        }

    }
}