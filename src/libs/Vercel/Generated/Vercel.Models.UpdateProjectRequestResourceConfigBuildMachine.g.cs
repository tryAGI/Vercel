
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class UpdateProjectRequestResourceConfigBuildMachine
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("architecture")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.UpdateProjectRequestResourceConfigBuildMachineArchitectureJsonConverter))]
        public global::Vercel.UpdateProjectRequestResourceConfigBuildMachineArchitecture? Architecture { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateProjectRequestResourceConfigBuildMachine" /> class.
        /// </summary>
        /// <param name="architecture"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UpdateProjectRequestResourceConfigBuildMachine(
            global::Vercel.UpdateProjectRequestResourceConfigBuildMachineArchitecture? architecture)
        {
            this.Architecture = architecture;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateProjectRequestResourceConfigBuildMachine" /> class.
        /// </summary>
        public UpdateProjectRequestResourceConfigBuildMachine()
        {
        }

    }
}