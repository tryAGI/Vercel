
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ClearPageIntegrityInventoryResponseDeleted
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("connectSrc")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double ConnectSrc { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("connectSrcOrigin")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double ConnectSrcOrigin { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("connectSrcUserNormalizationRules")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double ConnectSrcUserNormalizationRules { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("header")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double Header { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("script")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double Script { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ClearPageIntegrityInventoryResponseDeleted" /> class.
        /// </summary>
        /// <param name="connectSrc"></param>
        /// <param name="connectSrcOrigin"></param>
        /// <param name="connectSrcUserNormalizationRules"></param>
        /// <param name="header"></param>
        /// <param name="script"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ClearPageIntegrityInventoryResponseDeleted(
            double connectSrc,
            double connectSrcOrigin,
            double connectSrcUserNormalizationRules,
            double header,
            double script)
        {
            this.ConnectSrc = connectSrc;
            this.ConnectSrcOrigin = connectSrcOrigin;
            this.ConnectSrcUserNormalizationRules = connectSrcUserNormalizationRules;
            this.Header = header;
            this.Script = script;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ClearPageIntegrityInventoryResponseDeleted" /> class.
        /// </summary>
        public ClearPageIntegrityInventoryResponseDeleted()
        {
        }

    }
}