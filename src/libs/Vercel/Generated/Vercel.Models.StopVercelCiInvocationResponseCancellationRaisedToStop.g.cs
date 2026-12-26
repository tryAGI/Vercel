
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Present when the invocation was canceled first and stopped later. `requestedAt` and `requestedBy` then describe the cancel.
    /// </summary>
    public sealed partial class StopVercelCiInvocationResponseCancellationRaisedToStop
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("raisedAt")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double RaisedAt { get; set; }

        /// <summary>
        /// The team user who asked, or `{ "staff": true }` when Vercel staff asked.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("raisedBy")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.AnyOfJsonConverter<global::Vercel.StopVercelCiInvocationResponseCancellationRaisedToStopRaisedByVariant1, global::Vercel.StopVercelCiInvocationResponseCancellationRaisedToStopRaisedByVariant2>))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vercel.AnyOf<global::Vercel.StopVercelCiInvocationResponseCancellationRaisedToStopRaisedByVariant1, global::Vercel.StopVercelCiInvocationResponseCancellationRaisedToStopRaisedByVariant2> RaisedBy { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="StopVercelCiInvocationResponseCancellationRaisedToStop" /> class.
        /// </summary>
        /// <param name="raisedAt"></param>
        /// <param name="raisedBy">
        /// The team user who asked, or `{ "staff": true }` when Vercel staff asked.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public StopVercelCiInvocationResponseCancellationRaisedToStop(
            double raisedAt,
            global::Vercel.AnyOf<global::Vercel.StopVercelCiInvocationResponseCancellationRaisedToStopRaisedByVariant1, global::Vercel.StopVercelCiInvocationResponseCancellationRaisedToStopRaisedByVariant2> raisedBy)
        {
            this.RaisedAt = raisedAt;
            this.RaisedBy = raisedBy;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="StopVercelCiInvocationResponseCancellationRaisedToStop" /> class.
        /// </summary>
        public StopVercelCiInvocationResponseCancellationRaisedToStop()
        {
        }

    }
}