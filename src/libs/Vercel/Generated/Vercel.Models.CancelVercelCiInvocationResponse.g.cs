
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CancelVercelCiInvocationResponse
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("invocationId")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string InvocationId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("attempt")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double Attempt { get; set; }

        /// <summary>
        /// Who asked to end the invocation early, when, and how. Present from the moment of the request, so an invocation that has it and is still in progress is being canceled or stopped.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("cancellation")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vercel.CancelVercelCiInvocationResponseCancellation Cancellation { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CancelVercelCiInvocationResponse" /> class.
        /// </summary>
        /// <param name="invocationId"></param>
        /// <param name="attempt"></param>
        /// <param name="cancellation">
        /// Who asked to end the invocation early, when, and how. Present from the moment of the request, so an invocation that has it and is still in progress is being canceled or stopped.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CancelVercelCiInvocationResponse(
            string invocationId,
            double attempt,
            global::Vercel.CancelVercelCiInvocationResponseCancellation cancellation)
        {
            this.InvocationId = invocationId ?? throw new global::System.ArgumentNullException(nameof(invocationId));
            this.Attempt = attempt;
            this.Cancellation = cancellation ?? throw new global::System.ArgumentNullException(nameof(cancellation));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CancelVercelCiInvocationResponse" /> class.
        /// </summary>
        public CancelVercelCiInvocationResponse()
        {
        }

    }
}