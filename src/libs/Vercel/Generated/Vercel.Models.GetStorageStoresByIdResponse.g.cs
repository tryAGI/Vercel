
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class GetStorageStoresByIdResponse
    {
        /// <summary>
        /// The fields `SerializedStoreBase` picks from the store record, restated so that the OpenAPI spec documents them. The OpenAPI generator reads each property's type where it is declared. These fields are declared on the generic `DynamoDbStoreBase&lt;T, S&gt;`, eg. `type: T`, and the generator can't convert an unresolved type parameter. It then drops every picked field, so the spec listed no `id` or `name` for a store. Intersect a serialized store with this type where a handler sends it. The generator reads these declarations instead, and assigning a serialized store fails to compile if a field here stops matching the store record.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("store")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vercel.GetStorageStoresByIdResponseStore Store { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetStorageStoresByIdResponse" /> class.
        /// </summary>
        /// <param name="store">
        /// The fields `SerializedStoreBase` picks from the store record, restated so that the OpenAPI spec documents them. The OpenAPI generator reads each property's type where it is declared. These fields are declared on the generic `DynamoDbStoreBase&lt;T, S&gt;`, eg. `type: T`, and the generator can't convert an unresolved type parameter. It then drops every picked field, so the spec listed no `id` or `name` for a store. Intersect a serialized store with this type where a handler sends it. The generator reads these declarations instead, and assigning a serialized store fails to compile if a field here stops matching the store record.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetStorageStoresByIdResponse(
            global::Vercel.GetStorageStoresByIdResponseStore store)
        {
            this.Store = store ?? throw new global::System.ArgumentNullException(nameof(store));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetStorageStoresByIdResponse" /> class.
        /// </summary>
        public GetStorageStoresByIdResponse()
        {
        }

    }
}