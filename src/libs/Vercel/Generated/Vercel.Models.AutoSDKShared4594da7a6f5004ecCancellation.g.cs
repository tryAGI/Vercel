
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Who asked to end the invocation early, when, and how. Present from the moment of the request, so an invocation that has it and is still in progress is being canceled or stopped.
    /// </summary>
    public sealed partial class AutoSDKShared4594da7a6f5004ecCancellation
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
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("requestedBy")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vercel.AutoSDKShared4594da7a6f5004ecCancellationRequestedBy RequestedBy { get; set; }

        /// <summary>
        /// Present when the invocation was canceled first and stopped later. `requestedAt` and `requestedBy` then describe the cancel.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("raisedToStop")]
        public global::Vercel.AutoSDKShared4594da7a6f5004ecCancellationRaisedToStop? RaisedToStop { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoSDKShared4594da7a6f5004ecCancellation" /> class.
        /// </summary>
        /// <param name="mode">
        /// "cancel" starts no new work and lets work that is already running finish. "stop" also interrupts the work that is running.
        /// </param>
        /// <param name="requestedAt"></param>
        /// <param name="requestedBy"></param>
        /// <param name="raisedToStop">
        /// Present when the invocation was canceled first and stopped later. `requestedAt` and `requestedBy` then describe the cancel.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AutoSDKShared4594da7a6f5004ecCancellation(
            string mode,
            double requestedAt,
            global::Vercel.AutoSDKShared4594da7a6f5004ecCancellationRequestedBy requestedBy,
            global::Vercel.AutoSDKShared4594da7a6f5004ecCancellationRaisedToStop? raisedToStop)
        {
            this.Mode = mode;
            this.RequestedAt = requestedAt;
            this.RequestedBy = requestedBy ?? throw new global::System.ArgumentNullException(nameof(requestedBy));
            this.RaisedToStop = raisedToStop;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoSDKShared4594da7a6f5004ecCancellation" /> class.
        /// </summary>
        public AutoSDKShared4594da7a6f5004ecCancellation()
        {
        }

    }
}