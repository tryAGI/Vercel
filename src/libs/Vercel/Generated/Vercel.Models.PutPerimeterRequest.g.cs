
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class PutPerimeterRequest
    {
        /// <summary>
        /// `null` stores the perimeter without a policy.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("policy")]
        public object? Policy { get; set; }

        /// <summary>
        /// An empty array authorizes no workloads.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("authorizedWorkloads")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Vercel.PutPerimeterRequestAuthorizedWorkload> AuthorizedWorkloads { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("defaultRoute")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.OneOfJsonConverter<global::Vercel.PutPerimeterRequestDefaultRouteVariant1, global::Vercel.PutPerimeterRequestDefaultRouteVariant2>))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vercel.OneOf<global::Vercel.PutPerimeterRequestDefaultRouteVariant1, global::Vercel.PutPerimeterRequestDefaultRouteVariant2> DefaultRoute { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("routes")]
        public global::System.Collections.Generic.IList<global::Vercel.PutPerimeterRequestRoute>? Routes { get; set; }

        /// <summary>
        /// A description of the change.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        public string? Description { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PutPerimeterRequest" /> class.
        /// </summary>
        /// <param name="authorizedWorkloads">
        /// An empty array authorizes no workloads.
        /// </param>
        /// <param name="defaultRoute"></param>
        /// <param name="policy">
        /// `null` stores the perimeter without a policy.
        /// </param>
        /// <param name="routes"></param>
        /// <param name="description">
        /// A description of the change.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PutPerimeterRequest(
            global::System.Collections.Generic.IList<global::Vercel.PutPerimeterRequestAuthorizedWorkload> authorizedWorkloads,
            global::Vercel.OneOf<global::Vercel.PutPerimeterRequestDefaultRouteVariant1, global::Vercel.PutPerimeterRequestDefaultRouteVariant2> defaultRoute,
            object? policy,
            global::System.Collections.Generic.IList<global::Vercel.PutPerimeterRequestRoute>? routes,
            string? description)
        {
            this.Policy = policy;
            this.AuthorizedWorkloads = authorizedWorkloads ?? throw new global::System.ArgumentNullException(nameof(authorizedWorkloads));
            this.DefaultRoute = defaultRoute;
            this.Routes = routes;
            this.Description = description;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PutPerimeterRequest" /> class.
        /// </summary>
        public PutPerimeterRequest()
        {
        }

    }
}