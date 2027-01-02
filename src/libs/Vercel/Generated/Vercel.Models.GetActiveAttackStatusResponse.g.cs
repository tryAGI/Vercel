
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class GetActiveAttackStatusResponse
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("anomalies")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Vercel.GetActiveAttackStatusResponseAnomalie> Anomalies { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetActiveAttackStatusResponse" /> class.
        /// </summary>
        /// <param name="anomalies"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetActiveAttackStatusResponse(
            global::System.Collections.Generic.IList<global::Vercel.GetActiveAttackStatusResponseAnomalie> anomalies)
        {
            this.Anomalies = anomalies ?? throw new global::System.ArgumentNullException(nameof(anomalies));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetActiveAttackStatusResponse" /> class.
        /// </summary>
        public GetActiveAttackStatusResponse()
        {
        }

    }
}