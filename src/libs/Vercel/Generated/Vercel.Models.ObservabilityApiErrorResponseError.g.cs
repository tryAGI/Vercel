
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ObservabilityApiErrorResponseError
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("code")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.ObservabilityApiErrorResponseErrorCodeJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vercel.ObservabilityApiErrorResponseErrorCode Code { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("message")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Message { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("reason")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.ObservabilityApiErrorResponseErrorReasonJsonConverter))]
        public global::Vercel.ObservabilityApiErrorResponseErrorReason? Reason { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("availableFrom")]
        public global::System.DateTime? AvailableFrom { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("limit")]
        public global::Vercel.ObservabilityApiErrorResponseErrorLimit? Limit { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("issues")]
        public global::System.Collections.Generic.IList<global::Vercel.ObservabilityApiErrorResponseErrorIssue>? Issues { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("queryId")]
        public string? QueryId { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ObservabilityApiErrorResponseError" /> class.
        /// </summary>
        /// <param name="code"></param>
        /// <param name="message"></param>
        /// <param name="reason"></param>
        /// <param name="availableFrom"></param>
        /// <param name="limit"></param>
        /// <param name="issues"></param>
        /// <param name="queryId"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ObservabilityApiErrorResponseError(
            global::Vercel.ObservabilityApiErrorResponseErrorCode code,
            string message,
            global::Vercel.ObservabilityApiErrorResponseErrorReason? reason,
            global::System.DateTime? availableFrom,
            global::Vercel.ObservabilityApiErrorResponseErrorLimit? limit,
            global::System.Collections.Generic.IList<global::Vercel.ObservabilityApiErrorResponseErrorIssue>? issues,
            string? queryId)
        {
            this.Code = code;
            this.Message = message ?? throw new global::System.ArgumentNullException(nameof(message));
            this.Reason = reason;
            this.AvailableFrom = availableFrom;
            this.Limit = limit;
            this.Issues = issues;
            this.QueryId = queryId;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ObservabilityApiErrorResponseError" /> class.
        /// </summary>
        public ObservabilityApiErrorResponseError()
        {
        }

    }
}