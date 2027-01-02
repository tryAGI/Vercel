
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Who asked to end the invocation early, when, and how. Present from the moment of the request, so an invocation that has it and is still in progress is being canceled or stopped.
    /// </summary>
    public sealed partial class CancelVercelCiInvocationResponseCancellation
    {
        /// <summary>
        /// "cancel" starts no new work and lets work that is already running finish. "stop" also interrupts the work that is running.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("mode")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Mode { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("requestedAt")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double RequestedAt { get; set; }

        /// <summary>
        /// The team user who asked, or `{ "staff": true }` when Vercel staff asked.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("requestedBy")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.AnyOfJsonConverter<global::Vercel.CancelVercelCiInvocationResponseCancellationRequestedByVariant1, global::Vercel.CancelVercelCiInvocationResponseCancellationRequestedByVariant2>))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vercel.AnyOf<global::Vercel.CancelVercelCiInvocationResponseCancellationRequestedByVariant1, global::Vercel.CancelVercelCiInvocationResponseCancellationRequestedByVariant2> RequestedBy { get; set; }

        /// <summary>
        /// Present when the invocation was canceled first and stopped later. `requestedAt` and `requestedBy` then describe the cancel.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("raisedToStop")]
        public global::Vercel.CancelVercelCiInvocationResponseCancellationRaisedToStop? RaisedToStop { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CancelVercelCiInvocationResponseCancellation" /> class.
        /// </summary>
        /// <param name="mode">
        /// "cancel" starts no new work and lets work that is already running finish. "stop" also interrupts the work that is running.
        /// </param>
        /// <param name="requestedAt"></param>
        /// <param name="requestedBy">
        /// The team user who asked, or `{ "staff": true }` when Vercel staff asked.
        /// </param>
        /// <param name="raisedToStop">
        /// Present when the invocation was canceled first and stopped later. `requestedAt` and `requestedBy` then describe the cancel.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CancelVercelCiInvocationResponseCancellation(
            string mode,
            double requestedAt,
            global::Vercel.AnyOf<global::Vercel.CancelVercelCiInvocationResponseCancellationRequestedByVariant1, global::Vercel.CancelVercelCiInvocationResponseCancellationRequestedByVariant2> requestedBy,
            global::Vercel.CancelVercelCiInvocationResponseCancellationRaisedToStop? raisedToStop)
        {
            this.Mode = mode;
            this.RequestedAt = requestedAt;
            this.RequestedBy = requestedBy;
            this.RaisedToStop = raisedToStop;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CancelVercelCiInvocationResponseCancellation" /> class.
        /// </summary>
        public CancelVercelCiInvocationResponseCancellation()
        {
        }

    }
}