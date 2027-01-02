
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Matches traffic on any of its domains or CIDRs.
    /// </summary>
    public sealed partial class PerimeterRouteVariant2Match
    {
        /// <summary>
        /// IPv4 network addresses with a prefix length.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("cidrs")]
        public global::System.Collections.Generic.IList<string>? Cidrs { get; set; }

        /// <summary>
        /// Matched against the TLS SNI or HTTP Host. Supports a leading wildcard like `*.example.com`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("domains")]
        public global::System.Collections.Generic.IList<string>? Domains { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PerimeterRouteVariant2Match" /> class.
        /// </summary>
        /// <param name="cidrs">
        /// IPv4 network addresses with a prefix length.
        /// </param>
        /// <param name="domains">
        /// Matched against the TLS SNI or HTTP Host. Supports a leading wildcard like `*.example.com`.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PerimeterRouteVariant2Match(
            global::System.Collections.Generic.IList<string>? cidrs,
            global::System.Collections.Generic.IList<string>? domains)
        {
            this.Cidrs = cidrs;
            this.Domains = domains;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PerimeterRouteVariant2Match" /> class.
        /// </summary>
        public PerimeterRouteVariant2Match()
        {
        }

    }
}