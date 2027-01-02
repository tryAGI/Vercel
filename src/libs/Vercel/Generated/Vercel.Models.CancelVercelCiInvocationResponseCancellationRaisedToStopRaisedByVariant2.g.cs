
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CancelVercelCiInvocationResponseCancellationRaisedToStopRaisedByVariant2
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("staff")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool Staff { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CancelVercelCiInvocationResponseCancellationRaisedToStopRaisedByVariant2" /> class.
        /// </summary>
        /// <param name="staff"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CancelVercelCiInvocationResponseCancellationRaisedToStopRaisedByVariant2(
            bool staff)
        {
            this.Staff = staff;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CancelVercelCiInvocationResponseCancellationRaisedToStopRaisedByVariant2" /> class.
        /// </summary>
        public CancelVercelCiInvocationResponseCancellationRaisedToStopRaisedByVariant2()
        {
        }

    }
}