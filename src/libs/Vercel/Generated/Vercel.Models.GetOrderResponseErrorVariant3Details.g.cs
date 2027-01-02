
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class GetOrderResponseErrorVariant3Details
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tlds")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Vercel.GetOrderResponseErrorVariant3DetailsTld> Tlds { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetOrderResponseErrorVariant3Details" /> class.
        /// </summary>
        /// <param name="tlds"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetOrderResponseErrorVariant3Details(
            global::System.Collections.Generic.IList<global::Vercel.GetOrderResponseErrorVariant3DetailsTld> tlds)
        {
            this.Tlds = tlds ?? throw new global::System.ArgumentNullException(nameof(tlds));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetOrderResponseErrorVariant3Details" /> class.
        /// </summary>
        public GetOrderResponseErrorVariant3Details()
        {
        }

    }
}