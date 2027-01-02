
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CreatePerimeterRequestRouteMatch
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("domains")]
        public global::System.Collections.Generic.IList<string>? Domains { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("cidrs")]
        public global::System.Collections.Generic.IList<string>? Cidrs { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreatePerimeterRequestRouteMatch" /> class.
        /// </summary>
        /// <param name="domains"></param>
        /// <param name="cidrs"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreatePerimeterRequestRouteMatch(
            global::System.Collections.Generic.IList<string>? domains,
            global::System.Collections.Generic.IList<string>? cidrs)
        {
            this.Domains = domains;
            this.Cidrs = cidrs;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreatePerimeterRequestRouteMatch" /> class.
        /// </summary>
        public CreatePerimeterRequestRouteMatch()
        {
        }

    }
}