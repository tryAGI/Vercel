
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Present when the invocation was canceled first and stopped later. `requestedAt` and `requestedBy` then describe the cancel.
    /// </summary>
    public sealed partial class AutoSDKSharedd665b271bae042f3CancellationRaisedToStop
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
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.AnyOfJsonConverter<global::Vercel.AutoSDKSharedd665b271bae042f3CancellationRaisedToStopRaisedByVariant1, global::Vercel.AutoSDKSharedd665b271bae042f3CancellationRaisedToStopRaisedByVariant2>))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vercel.AnyOf<global::Vercel.AutoSDKSharedd665b271bae042f3CancellationRaisedToStopRaisedByVariant1, global::Vercel.AutoSDKSharedd665b271bae042f3CancellationRaisedToStopRaisedByVariant2> RaisedBy { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoSDKSharedd665b271bae042f3CancellationRaisedToStop" /> class.
        /// </summary>
        /// <param name="raisedAt"></param>
        /// <param name="raisedBy">
        /// The team user who asked, or `{ "staff": true }` when Vercel staff asked.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AutoSDKSharedd665b271bae042f3CancellationRaisedToStop(
            double raisedAt,
            global::Vercel.AnyOf<global::Vercel.AutoSDKSharedd665b271bae042f3CancellationRaisedToStopRaisedByVariant1, global::Vercel.AutoSDKSharedd665b271bae042f3CancellationRaisedToStopRaisedByVariant2> raisedBy)
        {
            this.RaisedAt = raisedAt;
            this.RaisedBy = raisedBy;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoSDKSharedd665b271bae042f3CancellationRaisedToStop" /> class.
        /// </summary>
        public AutoSDKSharedd665b271bae042f3CancellationRaisedToStop()
        {
        }

    }
}