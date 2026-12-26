
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Project resource config returned by the API. `buildMachineType` is a fixed machine type or `elastic`; the active Elastic machine is reported through `elasticBuildMachine`.
    /// </summary>
    public sealed partial class AutoSDKShared46d8fc1952afeead
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("buildMachine")]
        public global::Vercel.AutoSDKShared46d8fc1952afeeadBuildMachine? BuildMachine { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("buildMachineElasticLastUpdated")]
        public double? BuildMachineElasticLastUpdated { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("buildMachineElasticReason")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.AutoSDKShared46d8fc1952afeeadBuildMachineElasticReasonJsonConverter))]
        public global::Vercel.AutoSDKShared46d8fc1952afeeadBuildMachineElasticReason? BuildMachineElasticReason { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("buildMachineElasticTransition")]
        public global::Vercel.AutoSDKShared46d8fc1952afeeadBuildMachineElasticTransition? BuildMachineElasticTransition { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("buildMachineSelection")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.AutoSDKShared46d8fc1952afeeadBuildMachineSelectionJsonConverter))]
        public global::Vercel.AutoSDKShared46d8fc1952afeeadBuildMachineSelection? BuildMachineSelection { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("buildQueue")]
        public global::Vercel.AutoSDKShared46d8fc1952afeeadBuildQueue? BuildQueue { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("elasticBuildMachine")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.OneOfJsonConverter<global::Vercel.AutoSDKShared46d8fc1952afeeadElasticBuildMachineVariant1, global::Vercel.AutoSDKShared46d8fc1952afeeadElasticBuildMachineVariant2, global::Vercel.AutoSDKShared46d8fc1952afeeadElasticBuildMachineVariant3, global::Vercel.AutoSDKShared46d8fc1952afeeadElasticBuildMachineVariant4>))]
        public global::Vercel.OneOf<global::Vercel.AutoSDKShared46d8fc1952afeeadElasticBuildMachineVariant1, global::Vercel.AutoSDKShared46d8fc1952afeeadElasticBuildMachineVariant2, global::Vercel.AutoSDKShared46d8fc1952afeeadElasticBuildMachineVariant3, global::Vercel.AutoSDKShared46d8fc1952afeeadElasticBuildMachineVariant4>? ElasticBuildMachine { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("elasticConcurrencyEnabled")]
        public bool? ElasticConcurrencyEnabled { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("enableFunctionsBeta")]
        public bool? EnableFunctionsBeta { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("fluid")]
        public bool? Fluid { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("functionDefaultMemoryType")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.AutoSDKShared46d8fc1952afeeadFunctionDefaultMemoryTypeJsonConverter))]
        public global::Vercel.AutoSDKShared46d8fc1952afeeadFunctionDefaultMemoryType? FunctionDefaultMemoryType { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("functionDefaultRegions")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> FunctionDefaultRegions { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("functionDefaultTimeout")]
        public double? FunctionDefaultTimeout { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("functionZeroConfigFailover")]
        public bool? FunctionZeroConfigFailover { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("isNSNBDisabled")]
        public bool? IsNSNBDisabled { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("buildMachineType")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.AutoSDKShared46d8fc1952afeeadBuildMachineTypeJsonConverter))]
        public global::Vercel.AutoSDKShared46d8fc1952afeeadBuildMachineType? BuildMachineType { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoSDKShared46d8fc1952afeead" /> class.
        /// </summary>
        /// <param name="functionDefaultRegions"></param>
        /// <param name="buildMachine"></param>
        /// <param name="buildMachineElasticLastUpdated"></param>
        /// <param name="buildMachineElasticReason"></param>
        /// <param name="buildMachineElasticTransition"></param>
        /// <param name="buildMachineSelection"></param>
        /// <param name="buildQueue"></param>
        /// <param name="elasticBuildMachine"></param>
        /// <param name="elasticConcurrencyEnabled"></param>
        /// <param name="enableFunctionsBeta"></param>
        /// <param name="fluid"></param>
        /// <param name="functionDefaultMemoryType"></param>
        /// <param name="functionDefaultTimeout"></param>
        /// <param name="functionZeroConfigFailover"></param>
        /// <param name="isNSNBDisabled"></param>
        /// <param name="buildMachineType"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AutoSDKShared46d8fc1952afeead(
            global::System.Collections.Generic.IList<string> functionDefaultRegions,
            global::Vercel.AutoSDKShared46d8fc1952afeeadBuildMachine? buildMachine,
            double? buildMachineElasticLastUpdated,
            global::Vercel.AutoSDKShared46d8fc1952afeeadBuildMachineElasticReason? buildMachineElasticReason,
            global::Vercel.AutoSDKShared46d8fc1952afeeadBuildMachineElasticTransition? buildMachineElasticTransition,
            global::Vercel.AutoSDKShared46d8fc1952afeeadBuildMachineSelection? buildMachineSelection,
            global::Vercel.AutoSDKShared46d8fc1952afeeadBuildQueue? buildQueue,
            global::Vercel.OneOf<global::Vercel.AutoSDKShared46d8fc1952afeeadElasticBuildMachineVariant1, global::Vercel.AutoSDKShared46d8fc1952afeeadElasticBuildMachineVariant2, global::Vercel.AutoSDKShared46d8fc1952afeeadElasticBuildMachineVariant3, global::Vercel.AutoSDKShared46d8fc1952afeeadElasticBuildMachineVariant4>? elasticBuildMachine,
            bool? elasticConcurrencyEnabled,
            bool? enableFunctionsBeta,
            bool? fluid,
            global::Vercel.AutoSDKShared46d8fc1952afeeadFunctionDefaultMemoryType? functionDefaultMemoryType,
            double? functionDefaultTimeout,
            bool? functionZeroConfigFailover,
            bool? isNSNBDisabled,
            global::Vercel.AutoSDKShared46d8fc1952afeeadBuildMachineType? buildMachineType)
        {
            this.BuildMachine = buildMachine;
            this.BuildMachineElasticLastUpdated = buildMachineElasticLastUpdated;
            this.BuildMachineElasticReason = buildMachineElasticReason;
            this.BuildMachineElasticTransition = buildMachineElasticTransition;
            this.BuildMachineSelection = buildMachineSelection;
            this.BuildQueue = buildQueue;
            this.ElasticBuildMachine = elasticBuildMachine;
            this.ElasticConcurrencyEnabled = elasticConcurrencyEnabled;
            this.EnableFunctionsBeta = enableFunctionsBeta;
            this.Fluid = fluid;
            this.FunctionDefaultMemoryType = functionDefaultMemoryType;
            this.FunctionDefaultRegions = functionDefaultRegions ?? throw new global::System.ArgumentNullException(nameof(functionDefaultRegions));
            this.FunctionDefaultTimeout = functionDefaultTimeout;
            this.FunctionZeroConfigFailover = functionZeroConfigFailover;
            this.IsNSNBDisabled = isNSNBDisabled;
            this.BuildMachineType = buildMachineType;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoSDKShared46d8fc1952afeead" /> class.
        /// </summary>
        public AutoSDKShared46d8fc1952afeead()
        {
        }

    }
}