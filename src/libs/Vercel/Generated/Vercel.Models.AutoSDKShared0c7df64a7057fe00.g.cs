
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AutoSDKShared0c7df64a7057fe00
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("affinity")]
        public global::Vercel.AutoSDKShared0c7df64a7057fe00Affinity? Affinity { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("architecture")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.AutoSDKShared0c7df64a7057fe00ArchitectureJsonConverter))]
        public global::Vercel.AutoSDKShared0c7df64a7057fe00Architecture? Architecture { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("excludeFiles")]
        public string? ExcludeFiles { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("functionFailoverRegions")]
        public global::System.Collections.Generic.IList<string>? FunctionFailoverRegions { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("includeFiles")]
        public string? IncludeFiles { get; set; }

        /// <summary>
        /// Overrides how dependencies are installed for this function. An empty string skips the install. Only honored by `@vercel/node`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("installCommand")]
        public string? InstallCommand { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("maxConcurrency")]
        public double? MaxConcurrency { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("maxDuration")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.OneOfJsonConverter<double?, global::Vercel.AutoSDKShared0c7df64a7057fe00MaxDuration?>))]
        public global::Vercel.OneOf<double?, global::Vercel.AutoSDKShared0c7df64a7057fe00MaxDuration?>? MaxDuration { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("memory")]
        public double? Memory { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("perimeter")]
        public string? Perimeter { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("regions")]
        public global::System.Collections.Generic.IList<string>? Regions { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("runtime")]
        public string? Runtime { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("supportsCancellation")]
        public bool? SupportsCancellation { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("experimentalTriggers")]
        public global::System.Collections.Generic.IList<global::Vercel.OneOf<global::Vercel.AutoSDKShared0c7df64a7057fe00ExperimentalTriggerVariant1, global::Vercel.AutoSDKShared0c7df64a7057fe00ExperimentalTriggerVariant2, global::Vercel.AutoSDKShared0c7df64a7057fe00ExperimentalTriggerVariant3, global::Vercel.AutoSDKShared0c7df64a7057fe00ExperimentalTriggerVariant4>>? ExperimentalTriggers { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("triggers")]
        public global::System.Collections.Generic.IList<global::Vercel.OneOf<global::Vercel.AutoSDKShared0c7df64a7057fe00TriggerVariant1, global::Vercel.AutoSDKShared0c7df64a7057fe00TriggerVariant2, global::Vercel.AutoSDKShared0c7df64a7057fe00TriggerVariant3, global::Vercel.AutoSDKShared0c7df64a7057fe00TriggerVariant4>>? Triggers { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoSDKShared0c7df64a7057fe00" /> class.
        /// </summary>
        /// <param name="affinity"></param>
        /// <param name="architecture"></param>
        /// <param name="excludeFiles"></param>
        /// <param name="functionFailoverRegions"></param>
        /// <param name="includeFiles"></param>
        /// <param name="installCommand">
        /// Overrides how dependencies are installed for this function. An empty string skips the install. Only honored by `@vercel/node`.
        /// </param>
        /// <param name="maxConcurrency"></param>
        /// <param name="maxDuration"></param>
        /// <param name="memory"></param>
        /// <param name="perimeter"></param>
        /// <param name="regions"></param>
        /// <param name="runtime"></param>
        /// <param name="supportsCancellation"></param>
        /// <param name="experimentalTriggers"></param>
        /// <param name="triggers"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AutoSDKShared0c7df64a7057fe00(
            global::Vercel.AutoSDKShared0c7df64a7057fe00Affinity? affinity,
            global::Vercel.AutoSDKShared0c7df64a7057fe00Architecture? architecture,
            string? excludeFiles,
            global::System.Collections.Generic.IList<string>? functionFailoverRegions,
            string? includeFiles,
            string? installCommand,
            double? maxConcurrency,
            global::Vercel.OneOf<double?, global::Vercel.AutoSDKShared0c7df64a7057fe00MaxDuration?>? maxDuration,
            double? memory,
            string? perimeter,
            global::System.Collections.Generic.IList<string>? regions,
            string? runtime,
            bool? supportsCancellation,
            global::System.Collections.Generic.IList<global::Vercel.OneOf<global::Vercel.AutoSDKShared0c7df64a7057fe00ExperimentalTriggerVariant1, global::Vercel.AutoSDKShared0c7df64a7057fe00ExperimentalTriggerVariant2, global::Vercel.AutoSDKShared0c7df64a7057fe00ExperimentalTriggerVariant3, global::Vercel.AutoSDKShared0c7df64a7057fe00ExperimentalTriggerVariant4>>? experimentalTriggers,
            global::System.Collections.Generic.IList<global::Vercel.OneOf<global::Vercel.AutoSDKShared0c7df64a7057fe00TriggerVariant1, global::Vercel.AutoSDKShared0c7df64a7057fe00TriggerVariant2, global::Vercel.AutoSDKShared0c7df64a7057fe00TriggerVariant3, global::Vercel.AutoSDKShared0c7df64a7057fe00TriggerVariant4>>? triggers)
        {
            this.Affinity = affinity;
            this.Architecture = architecture;
            this.ExcludeFiles = excludeFiles;
            this.FunctionFailoverRegions = functionFailoverRegions;
            this.IncludeFiles = includeFiles;
            this.InstallCommand = installCommand;
            this.MaxConcurrency = maxConcurrency;
            this.MaxDuration = maxDuration;
            this.Memory = memory;
            this.Perimeter = perimeter;
            this.Regions = regions;
            this.Runtime = runtime;
            this.SupportsCancellation = supportsCancellation;
            this.ExperimentalTriggers = experimentalTriggers;
            this.Triggers = triggers;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoSDKShared0c7df64a7057fe00" /> class.
        /// </summary>
        public AutoSDKShared0c7df64a7057fe00()
        {
        }

    }
}