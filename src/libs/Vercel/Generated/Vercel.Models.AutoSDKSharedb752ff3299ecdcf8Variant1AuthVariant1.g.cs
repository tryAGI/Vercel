
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AutoSDKSharedb752ff3299ecdcf8Variant1AuthVariant1
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Type { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("mode")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Mode { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("audience")]
        public string? Audience { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoSDKSharedb752ff3299ecdcf8Variant1AuthVariant1" /> class.
        /// </summary>
        /// <param name="type"></param>
        /// <param name="mode"></param>
        /// <param name="audience"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AutoSDKSharedb752ff3299ecdcf8Variant1AuthVariant1(
            string type,
            string mode,
            string? audience)
        {
            this.Type = type ?? throw new global::System.ArgumentNullException(nameof(type));
            this.Mode = mode ?? throw new global::System.ArgumentNullException(nameof(mode));
            this.Audience = audience;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoSDKSharedb752ff3299ecdcf8Variant1AuthVariant1" /> class.
        /// </summary>
        public AutoSDKSharedb752ff3299ecdcf8Variant1AuthVariant1()
        {
        }

    }
}