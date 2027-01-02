
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Static capability signals extracted from a script body at scan time.
    /// </summary>
    public sealed partial class AutoSDKShared6b0410b84d032651StaticSignals
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("destinationHosts")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> DestinationHosts { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("hasDynamicDestinations")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool HasDynamicDestinations { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("inputCapture")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> InputCapture { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("networkApis")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> NetworkApis { get; set; }

        /// <summary>
        /// Obfuscation measurements. Optional and absent on rows scanned before obfuscation shipped — treat absent as "not assessed", never "clean".
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("obfuscation")]
        public global::Vercel.AutoSDKShared6b0410b84d032651StaticSignalsObfuscation? Obfuscation { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("targetingKeywords")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> TargetingKeywords { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoSDKShared6b0410b84d032651StaticSignals" /> class.
        /// </summary>
        /// <param name="destinationHosts"></param>
        /// <param name="hasDynamicDestinations"></param>
        /// <param name="inputCapture"></param>
        /// <param name="networkApis"></param>
        /// <param name="targetingKeywords"></param>
        /// <param name="obfuscation">
        /// Obfuscation measurements. Optional and absent on rows scanned before obfuscation shipped — treat absent as "not assessed", never "clean".
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AutoSDKShared6b0410b84d032651StaticSignals(
            global::System.Collections.Generic.IList<string> destinationHosts,
            bool hasDynamicDestinations,
            global::System.Collections.Generic.IList<string> inputCapture,
            global::System.Collections.Generic.IList<string> networkApis,
            global::System.Collections.Generic.IList<string> targetingKeywords,
            global::Vercel.AutoSDKShared6b0410b84d032651StaticSignalsObfuscation? obfuscation)
        {
            this.DestinationHosts = destinationHosts ?? throw new global::System.ArgumentNullException(nameof(destinationHosts));
            this.HasDynamicDestinations = hasDynamicDestinations;
            this.InputCapture = inputCapture ?? throw new global::System.ArgumentNullException(nameof(inputCapture));
            this.NetworkApis = networkApis ?? throw new global::System.ArgumentNullException(nameof(networkApis));
            this.Obfuscation = obfuscation;
            this.TargetingKeywords = targetingKeywords ?? throw new global::System.ArgumentNullException(nameof(targetingKeywords));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoSDKShared6b0410b84d032651StaticSignals" /> class.
        /// </summary>
        public AutoSDKShared6b0410b84d032651StaticSignals()
        {
        }

    }
}