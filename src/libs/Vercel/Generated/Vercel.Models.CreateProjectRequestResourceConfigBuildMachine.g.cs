
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CreateProjectRequestResourceConfigBuildMachine
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("architecture")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.CreateProjectRequestResourceConfigBuildMachineArchitectureJsonConverter))]
        public global::Vercel.CreateProjectRequestResourceConfigBuildMachineArchitecture? Architecture { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateProjectRequestResourceConfigBuildMachine" /> class.
        /// </summary>
        /// <param name="architecture"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateProjectRequestResourceConfigBuildMachine(
            global::Vercel.CreateProjectRequestResourceConfigBuildMachineArchitecture? architecture)
        {
            this.Architecture = architecture;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateProjectRequestResourceConfigBuildMachine" /> class.
        /// </summary>
        public CreateProjectRequestResourceConfigBuildMachine()
        {
        }

    }
}