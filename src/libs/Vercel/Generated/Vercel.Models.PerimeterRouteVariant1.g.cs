
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Traffic no rule matches uses `defaultRoute`. At most one rule is supported, and at most one of `defaultRoute` or a rule may target Secure Compute.
    /// </summary>
    public sealed partial class PerimeterRouteVariant1
    {
        /// <summary>
        /// Matches traffic on any of its domains or CIDRs.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("match")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vercel.PerimeterRouteVariant1Match Match { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("useDefault")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required object UseDefault { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PerimeterRouteVariant1" /> class.
        /// </summary>
        /// <param name="match">
        /// Matches traffic on any of its domains or CIDRs.
        /// </param>
        /// <param name="useDefault"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PerimeterRouteVariant1(
            global::Vercel.PerimeterRouteVariant1Match match,
            object useDefault)
        {
            this.Match = match ?? throw new global::System.ArgumentNullException(nameof(match));
            this.UseDefault = useDefault ?? throw new global::System.ArgumentNullException(nameof(useDefault));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PerimeterRouteVariant1" /> class.
        /// </summary>
        public PerimeterRouteVariant1()
        {
        }

    }
}