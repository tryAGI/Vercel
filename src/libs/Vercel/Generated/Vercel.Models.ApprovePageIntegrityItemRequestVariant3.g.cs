
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ApprovePageIntegrityItemRequestVariant3
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("kind")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.ApprovePageIntegrityItemRequestVariant3KindJsonConverter))]
        public global::Vercel.ApprovePageIntegrityItemRequestVariant3Kind Kind { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("justification")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Justification { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("allowlistScope")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.ApprovePageIntegrityItemRequestVariant3AllowlistScopeJsonConverter))]
        public global::Vercel.ApprovePageIntegrityItemRequestVariant3AllowlistScope? AllowlistScope { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("scope")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.ApprovePageIntegrityItemRequestVariant3ScopeJsonConverter))]
        public global::Vercel.ApprovePageIntegrityItemRequestVariant3Scope? Scope { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ApprovePageIntegrityItemRequestVariant3" /> class.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="justification"></param>
        /// <param name="kind"></param>
        /// <param name="allowlistScope"></param>
        /// <param name="scope"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ApprovePageIntegrityItemRequestVariant3(
            string id,
            string justification,
            global::Vercel.ApprovePageIntegrityItemRequestVariant3Kind kind,
            global::Vercel.ApprovePageIntegrityItemRequestVariant3AllowlistScope? allowlistScope,
            global::Vercel.ApprovePageIntegrityItemRequestVariant3Scope? scope)
        {
            this.Kind = kind;
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.Justification = justification ?? throw new global::System.ArgumentNullException(nameof(justification));
            this.AllowlistScope = allowlistScope;
            this.Scope = scope;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ApprovePageIntegrityItemRequestVariant3" /> class.
        /// </summary>
        public ApprovePageIntegrityItemRequestVariant3()
        {
        }

    }
}