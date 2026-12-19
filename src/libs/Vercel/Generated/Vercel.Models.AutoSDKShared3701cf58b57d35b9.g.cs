
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Project resource config returned by the API. `buildMachineType` is a fixed machine type or `elastic`; the active Elastic machine is reported through `elasticBuildMachine`.
    /// </summary>
    public sealed partial class AutoSDKShared3701cf58b57d35b9
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("buildMachineElasticLastUpdated")]
        public double? BuildMachineElasticLastUpdated { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("buildMachineElasticReason")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.AutoSDKShared3701cf58b57d35b9BuildMachineElasticReasonJsonConverter))]
        public global::Vercel.AutoSDKShared3701cf58b57d35b9BuildMachineElasticReason? BuildMachineElasticReason { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("buildMachineElasticTransition")]
        public global::Vercel.AutoSDKShared3701cf58b57d35b9BuildMachineElasticTransition? BuildMachineElasticTransition { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("buildMachineSelection")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.AutoSDKShared3701cf58b57d35b9BuildMachineSelectionJsonConverter))]
        public global::Vercel.AutoSDKShared3701cf58b57d35b9BuildMachineSelection? BuildMachineSelection { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("buildQueue")]
        public global::Vercel.AutoSDKShared3701cf58b57d35b9BuildQueue? BuildQueue { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("elasticBuildMachine")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.OneOfJsonConverter<global::Vercel.AutoSDKShared3701cf58b57d35b9ElasticBuildMachineVariant1, global::Vercel.AutoSDKShared3701cf58b57d35b9ElasticBuildMachineVariant2, global::Vercel.AutoSDKShared3701cf58b57d35b9ElasticBuildMachineVariant3, global::Vercel.AutoSDKShared3701cf58b57d35b9ElasticBuildMachineVariant4>))]
        public global::Vercel.OneOf<global::Vercel.AutoSDKShared3701cf58b57d35b9ElasticBuildMachineVariant1, global::Vercel.AutoSDKShared3701cf58b57d35b9ElasticBuildMachineVariant2, global::Vercel.AutoSDKShared3701cf58b57d35b9ElasticBuildMachineVariant3, global::Vercel.AutoSDKShared3701cf58b57d35b9ElasticBuildMachineVariant4>? ElasticBuildMachine { get; set; }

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
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.AutoSDKShared3701cf58b57d35b9FunctionDefaultMemoryTypeJsonConverter))]
        public global::Vercel.AutoSDKShared3701cf58b57d35b9FunctionDefaultMemoryType? FunctionDefaultMemoryType { get; set; }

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
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.AutoSDKShared3701cf58b57d35b9BuildMachineTypeJsonConverter))]
        public global::Vercel.AutoSDKShared3701cf58b57d35b9BuildMachineType? BuildMachineType { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoSDKShared3701cf58b57d35b9" /> class.
        /// </summary>
        /// <param name="functionDefaultRegions"></param>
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
        public AutoSDKShared3701cf58b57d35b9(
            global::System.Collections.Generic.IList<string> functionDefaultRegions,
            double? buildMachineElasticLastUpdated,
            global::Vercel.AutoSDKShared3701cf58b57d35b9BuildMachineElasticReason? buildMachineElasticReason,
            global::Vercel.AutoSDKShared3701cf58b57d35b9BuildMachineElasticTransition? buildMachineElasticTransition,
            global::Vercel.AutoSDKShared3701cf58b57d35b9BuildMachineSelection? buildMachineSelection,
            global::Vercel.AutoSDKShared3701cf58b57d35b9BuildQueue? buildQueue,
            global::Vercel.OneOf<global::Vercel.AutoSDKShared3701cf58b57d35b9ElasticBuildMachineVariant1, global::Vercel.AutoSDKShared3701cf58b57d35b9ElasticBuildMachineVariant2, global::Vercel.AutoSDKShared3701cf58b57d35b9ElasticBuildMachineVariant3, global::Vercel.AutoSDKShared3701cf58b57d35b9ElasticBuildMachineVariant4>? elasticBuildMachine,
            bool? elasticConcurrencyEnabled,
            bool? enableFunctionsBeta,
            bool? fluid,
            global::Vercel.AutoSDKShared3701cf58b57d35b9FunctionDefaultMemoryType? functionDefaultMemoryType,
            double? functionDefaultTimeout,
            bool? functionZeroConfigFailover,
            bool? isNSNBDisabled,
            global::Vercel.AutoSDKShared3701cf58b57d35b9BuildMachineType? buildMachineType)
        {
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
        /// Initializes a new instance of the <see cref="AutoSDKShared3701cf58b57d35b9" /> class.
        /// </summary>
        public AutoSDKShared3701cf58b57d35b9()
        {
        }

    }
}