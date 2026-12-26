
#nullable enable

namespace Vercel
{
    /// <summary>
    /// The Vercel managed credentials the sandbox has configured. Absent when it has none.<br/>
    /// Example: {"npm":true}
    /// </summary>
    public sealed partial class NamedSandboxCredentials
    {
        /// <summary>
        /// The sandbox can call AI Gateway models.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("aiGateway")]
        public bool? AiGateway { get; set; }

        /// <summary>
        /// The sandbox can install the team's private npm packages.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("npm")]
        public bool? Npm { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="NamedSandboxCredentials" /> class.
        /// </summary>
        /// <param name="aiGateway">
        /// The sandbox can call AI Gateway models.
        /// </param>
        /// <param name="npm">
        /// The sandbox can install the team's private npm packages.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public NamedSandboxCredentials(
            bool? aiGateway,
            bool? npm)
        {
            this.AiGateway = aiGateway;
            this.Npm = npm;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NamedSandboxCredentials" /> class.
        /// </summary>
        public NamedSandboxCredentials()
        {
        }

    }
}