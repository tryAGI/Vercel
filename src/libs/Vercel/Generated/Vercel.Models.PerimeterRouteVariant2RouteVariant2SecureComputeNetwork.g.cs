
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class PerimeterRouteVariant2RouteVariant2SecureComputeNetwork
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("networkId")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string NetworkId { get; set; }

        /// <summary>
        /// The Vercel region of the network, like `iad1`.<br/>
        /// Example: iad1
        /// </summary>
        /// <example>iad1</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("region")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Region { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PerimeterRouteVariant2RouteVariant2SecureComputeNetwork" /> class.
        /// </summary>
        /// <param name="networkId"></param>
        /// <param name="region">
        /// The Vercel region of the network, like `iad1`.<br/>
        /// Example: iad1
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PerimeterRouteVariant2RouteVariant2SecureComputeNetwork(
            string networkId,
            string region)
        {
            this.NetworkId = networkId ?? throw new global::System.ArgumentNullException(nameof(networkId));
            this.Region = region ?? throw new global::System.ArgumentNullException(nameof(region));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PerimeterRouteVariant2RouteVariant2SecureComputeNetwork" /> class.
        /// </summary>
        public PerimeterRouteVariant2RouteVariant2SecureComputeNetwork()
        {
        }

    }
}