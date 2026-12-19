
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Who asked to end the invocation early, when, and how. Present from the moment of the request, so an invocation that has it and is still in progress is being canceled or stopped.
    /// </summary>
    public sealed partial class AutoSDKSharedd665b271bae042f3Cancellation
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
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.AnyOfJsonConverter<global::Vercel.AutoSDKSharedd665b271bae042f3CancellationRequestedByVariant1, global::Vercel.AutoSDKSharedd665b271bae042f3CancellationRequestedByVariant2>))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vercel.AnyOf<global::Vercel.AutoSDKSharedd665b271bae042f3CancellationRequestedByVariant1, global::Vercel.AutoSDKSharedd665b271bae042f3CancellationRequestedByVariant2> RequestedBy { get; set; }

        /// <summary>
        /// Present when the invocation was canceled first and stopped later. `requestedAt` and `requestedBy` then describe the cancel.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("raisedToStop")]
        public global::Vercel.AutoSDKSharedd665b271bae042f3CancellationRaisedToStop? RaisedToStop { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoSDKSharedd665b271bae042f3Cancellation" /> class.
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
        public AutoSDKSharedd665b271bae042f3Cancellation(
            string mode,
            double requestedAt,
            global::Vercel.AnyOf<global::Vercel.AutoSDKSharedd665b271bae042f3CancellationRequestedByVariant1, global::Vercel.AutoSDKSharedd665b271bae042f3CancellationRequestedByVariant2> requestedBy,
            global::Vercel.AutoSDKSharedd665b271bae042f3CancellationRaisedToStop? raisedToStop)
        {
            this.Mode = mode;
            this.RequestedAt = requestedAt;
            this.RequestedBy = requestedBy;
            this.RaisedToStop = raisedToStop;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoSDKSharedd665b271bae042f3Cancellation" /> class.
        /// </summary>
        public AutoSDKSharedd665b271bae042f3Cancellation()
        {
        }

    }
}