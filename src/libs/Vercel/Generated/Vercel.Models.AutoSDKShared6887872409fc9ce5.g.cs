
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AutoSDKShared6887872409fc9ce5
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("decisionHistory")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Vercel.AutoSDKShared6887872409fc9ce5DecisionHistoryItem> DecisionHistory { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("firstSeen")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double FirstSeen { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("hash")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Hash { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("lastSeen")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double LastSeen { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("observationCount")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double ObservationCount { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sampleDeploymentId")]
        public string? SampleDeploymentId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("samplePath")]
        public string? SamplePath { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("value")]
        public string? Value { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoSDKShared6887872409fc9ce5" /> class.
        /// </summary>
        /// <param name="decisionHistory"></param>
        /// <param name="firstSeen"></param>
        /// <param name="hash"></param>
        /// <param name="lastSeen"></param>
        /// <param name="observationCount"></param>
        /// <param name="sampleDeploymentId"></param>
        /// <param name="samplePath"></param>
        /// <param name="value"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AutoSDKShared6887872409fc9ce5(
            global::System.Collections.Generic.IList<global::Vercel.AutoSDKShared6887872409fc9ce5DecisionHistoryItem> decisionHistory,
            double firstSeen,
            string hash,
            double lastSeen,
            double observationCount,
            string? sampleDeploymentId,
            string? samplePath,
            string? value)
        {
            this.DecisionHistory = decisionHistory ?? throw new global::System.ArgumentNullException(nameof(decisionHistory));
            this.FirstSeen = firstSeen;
            this.Hash = hash ?? throw new global::System.ArgumentNullException(nameof(hash));
            this.LastSeen = lastSeen;
            this.ObservationCount = observationCount;
            this.SampleDeploymentId = sampleDeploymentId;
            this.SamplePath = samplePath;
            this.Value = value;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoSDKShared6887872409fc9ce5" /> class.
        /// </summary>
        public AutoSDKShared6887872409fc9ce5()
        {
        }

    }
}