
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AutoSDKShared99ce5db9addb5a0bFilterV2
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("filter")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.OneOfJsonConverter<global::Vercel.AutoSDKShared99ce5db9addb5a0bFilterV2FilterVariant1, global::Vercel.AutoSDKShared99ce5db9addb5a0bFilterV2FilterVariant2, global::Vercel.AutoSDKShared99ce5db9addb5a0bFilterV2FilterVariant3>))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vercel.OneOf<global::Vercel.AutoSDKShared99ce5db9addb5a0bFilterV2FilterVariant1, global::Vercel.AutoSDKShared99ce5db9addb5a0bFilterV2FilterVariant2, global::Vercel.AutoSDKShared99ce5db9addb5a0bFilterV2FilterVariant3> Filter { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("version")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.AutoSDKShared99ce5db9addb5a0bFilterV2VersionJsonConverter))]
        public global::Vercel.AutoSDKShared99ce5db9addb5a0bFilterV2Version Version { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoSDKShared99ce5db9addb5a0bFilterV2" /> class.
        /// </summary>
        /// <param name="filter"></param>
        /// <param name="version"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AutoSDKShared99ce5db9addb5a0bFilterV2(
            global::Vercel.OneOf<global::Vercel.AutoSDKShared99ce5db9addb5a0bFilterV2FilterVariant1, global::Vercel.AutoSDKShared99ce5db9addb5a0bFilterV2FilterVariant2, global::Vercel.AutoSDKShared99ce5db9addb5a0bFilterV2FilterVariant3> filter,
            global::Vercel.AutoSDKShared99ce5db9addb5a0bFilterV2Version version)
        {
            this.Filter = filter;
            this.Version = version;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoSDKShared99ce5db9addb5a0bFilterV2" /> class.
        /// </summary>
        public AutoSDKShared99ce5db9addb5a0bFilterV2()
        {
        }

    }
}