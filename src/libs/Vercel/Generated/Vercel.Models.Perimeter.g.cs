
#nullable enable

namespace Vercel
{
    /// <summary>
    /// A Perimeter and its active configuration.
    /// </summary>
    public sealed partial class Perimeter
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("authorizedWorkloads")]
        public global::System.Collections.Generic.IList<global::Vercel.PerimeterAuthorizedWorkload>? AuthorizedWorkloads { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("defaultRoute")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.OneOfJsonConverter<global::Vercel.PerimeterDefaultRouteVariant1, global::Vercel.PerimeterDefaultRouteVariant2>))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vercel.OneOf<global::Vercel.PerimeterDefaultRouteVariant1, global::Vercel.PerimeterDefaultRouteVariant2> DefaultRoute { get; set; }

        /// <summary>
        /// Perimeter identity and version metadata.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("metadata")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vercel.PerimeterMetadata Metadata { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("policy")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.OneOfJsonConverter<global::Vercel.PerimeterPolicyVariant1, global::Vercel.PerimeterPolicyVariant2, global::Vercel.PerimeterPolicyVariant3>))]
        public global::Vercel.OneOf<global::Vercel.PerimeterPolicyVariant1, global::Vercel.PerimeterPolicyVariant2, global::Vercel.PerimeterPolicyVariant3>? Policy { get; set; }

        /// <summary>
        /// Traffic no rule matches uses `defaultRoute`. At most one rule is supported, and at most one of `defaultRoute` or a rule may target Secure Compute.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("routes")]
        public global::System.Collections.Generic.IList<global::Vercel.OneOf<global::Vercel.PerimeterRouteVariant1, global::Vercel.PerimeterRouteVariant2>>? Routes { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="Perimeter" /> class.
        /// </summary>
        /// <param name="defaultRoute"></param>
        /// <param name="metadata">
        /// Perimeter identity and version metadata.
        /// </param>
        /// <param name="authorizedWorkloads"></param>
        /// <param name="policy"></param>
        /// <param name="routes">
        /// Traffic no rule matches uses `defaultRoute`. At most one rule is supported, and at most one of `defaultRoute` or a rule may target Secure Compute.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public Perimeter(
            global::Vercel.OneOf<global::Vercel.PerimeterDefaultRouteVariant1, global::Vercel.PerimeterDefaultRouteVariant2> defaultRoute,
            global::Vercel.PerimeterMetadata metadata,
            global::System.Collections.Generic.IList<global::Vercel.PerimeterAuthorizedWorkload>? authorizedWorkloads,
            global::Vercel.OneOf<global::Vercel.PerimeterPolicyVariant1, global::Vercel.PerimeterPolicyVariant2, global::Vercel.PerimeterPolicyVariant3>? policy,
            global::System.Collections.Generic.IList<global::Vercel.OneOf<global::Vercel.PerimeterRouteVariant1, global::Vercel.PerimeterRouteVariant2>>? routes)
        {
            this.AuthorizedWorkloads = authorizedWorkloads;
            this.DefaultRoute = defaultRoute;
            this.Metadata = metadata ?? throw new global::System.ArgumentNullException(nameof(metadata));
            this.Policy = policy;
            this.Routes = routes;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Perimeter" /> class.
        /// </summary>
        public Perimeter()
        {
        }

    }
}