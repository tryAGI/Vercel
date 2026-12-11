
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Server-owned Elastic assignment; responses may fall back to the legacy label. Not accepted as input. Memory is measured in MiB.
    /// </summary>
    public sealed partial class AutoSDKShared3701cf58b57d35b9ElasticBuildMachineVariant3
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("cores")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double Cores { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("label")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.AutoSDKShared3701cf58b57d35b9ElasticBuildMachineVariant3LabelJsonConverter))]
        public global::Vercel.AutoSDKShared3701cf58b57d35b9ElasticBuildMachineVariant3Label Label { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("memory")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double Memory { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoSDKShared3701cf58b57d35b9ElasticBuildMachineVariant3" /> class.
        /// </summary>
        /// <param name="cores"></param>
        /// <param name="memory"></param>
        /// <param name="label"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AutoSDKShared3701cf58b57d35b9ElasticBuildMachineVariant3(
            double cores,
            double memory,
            global::Vercel.AutoSDKShared3701cf58b57d35b9ElasticBuildMachineVariant3Label label)
        {
            this.Cores = cores;
            this.Label = label;
            this.Memory = memory;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoSDKShared3701cf58b57d35b9ElasticBuildMachineVariant3" /> class.
        /// </summary>
        public AutoSDKShared3701cf58b57d35b9ElasticBuildMachineVariant3()
        {
        }

    }
}