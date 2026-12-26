
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class PutPageIntegrityConfigRequestEnabledForPath
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("match")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.PutPageIntegrityConfigRequestEnabledForPathMatchJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vercel.PutPageIntegrityConfigRequestEnabledForPathMatch Match { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("value")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Value { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PutPageIntegrityConfigRequestEnabledForPath" /> class.
        /// </summary>
        /// <param name="match"></param>
        /// <param name="value"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PutPageIntegrityConfigRequestEnabledForPath(
            global::Vercel.PutPageIntegrityConfigRequestEnabledForPathMatch match,
            string value)
        {
            this.Match = match;
            this.Value = value ?? throw new global::System.ArgumentNullException(nameof(value));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PutPageIntegrityConfigRequestEnabledForPath" /> class.
        /// </summary>
        public PutPageIntegrityConfigRequestEnabledForPath()
        {
        }

    }
}