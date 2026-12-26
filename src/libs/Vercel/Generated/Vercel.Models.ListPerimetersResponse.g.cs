
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ListPerimetersResponse
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("pagination")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vercel.ListPerimetersResponsePagination Pagination { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("perimeters")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Vercel.ListPerimetersResponsePerimeter> Perimeters { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ListPerimetersResponse" /> class.
        /// </summary>
        /// <param name="pagination"></param>
        /// <param name="perimeters"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ListPerimetersResponse(
            global::Vercel.ListPerimetersResponsePagination pagination,
            global::System.Collections.Generic.IList<global::Vercel.ListPerimetersResponsePerimeter> perimeters)
        {
            this.Pagination = pagination ?? throw new global::System.ArgumentNullException(nameof(pagination));
            this.Perimeters = perimeters ?? throw new global::System.ArgumentNullException(nameof(perimeters));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ListPerimetersResponse" /> class.
        /// </summary>
        public ListPerimetersResponse()
        {
        }

    }
}