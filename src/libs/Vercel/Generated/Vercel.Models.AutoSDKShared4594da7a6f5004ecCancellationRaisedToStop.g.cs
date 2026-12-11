
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Present when the invocation was canceled first and stopped later. `requestedAt` and `requestedBy` then describe the cancel.
    /// </summary>
    public sealed partial class AutoSDKShared4594da7a6f5004ecCancellationRaisedToStop
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("raisedAt")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double RaisedAt { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("raisedBy")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vercel.AutoSDKShared4594da7a6f5004ecCancellationRaisedToStopRaisedBy RaisedBy { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoSDKShared4594da7a6f5004ecCancellationRaisedToStop" /> class.
        /// </summary>
        /// <param name="raisedAt"></param>
        /// <param name="raisedBy"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AutoSDKShared4594da7a6f5004ecCancellationRaisedToStop(
            double raisedAt,
            global::Vercel.AutoSDKShared4594da7a6f5004ecCancellationRaisedToStopRaisedBy raisedBy)
        {
            this.RaisedAt = raisedAt;
            this.RaisedBy = raisedBy ?? throw new global::System.ArgumentNullException(nameof(raisedBy));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoSDKShared4594da7a6f5004ecCancellationRaisedToStop" /> class.
        /// </summary>
        public AutoSDKShared4594da7a6f5004ecCancellationRaisedToStop()
        {
        }

    }
}