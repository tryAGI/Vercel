
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Obfuscation measurements. Optional and absent on rows scanned before obfuscation shipped — treat absent as "not assessed", never "clean".
    /// </summary>
    public sealed partial class AutoSDKShared6b0410b84d032651StaticSignalsObfuscation
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("computedMemberRatio")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double ComputedMemberRatio { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("encodedExecutionDensity")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double EncodedExecutionDensity { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("hexIdentifierRatio")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double HexIdentifierRatio { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("highEntropyLiteralRatio")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double HighEntropyLiteralRatio { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("indirectExecutionChain")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double IndirectExecutionChain { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("stringArrayIndirection")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double StringArrayIndirection { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoSDKShared6b0410b84d032651StaticSignalsObfuscation" /> class.
        /// </summary>
        /// <param name="computedMemberRatio"></param>
        /// <param name="encodedExecutionDensity"></param>
        /// <param name="hexIdentifierRatio"></param>
        /// <param name="highEntropyLiteralRatio"></param>
        /// <param name="indirectExecutionChain"></param>
        /// <param name="stringArrayIndirection"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AutoSDKShared6b0410b84d032651StaticSignalsObfuscation(
            double computedMemberRatio,
            double encodedExecutionDensity,
            double hexIdentifierRatio,
            double highEntropyLiteralRatio,
            double indirectExecutionChain,
            double stringArrayIndirection)
        {
            this.ComputedMemberRatio = computedMemberRatio;
            this.EncodedExecutionDensity = encodedExecutionDensity;
            this.HexIdentifierRatio = hexIdentifierRatio;
            this.HighEntropyLiteralRatio = highEntropyLiteralRatio;
            this.IndirectExecutionChain = indirectExecutionChain;
            this.StringArrayIndirection = stringArrayIndirection;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoSDKShared6b0410b84d032651StaticSignalsObfuscation" /> class.
        /// </summary>
        public AutoSDKShared6b0410b84d032651StaticSignalsObfuscation()
        {
        }

    }
}