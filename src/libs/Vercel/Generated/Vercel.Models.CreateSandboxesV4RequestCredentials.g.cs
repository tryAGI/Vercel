
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Managed credentials to provision for the sandbox.
    /// </summary>
    public sealed partial class CreateSandboxesV4RequestCredentials
    {
        /// <summary>
        /// The sandbox can install the team's private npm packages.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("npm")]
        public object? Npm { get; set; }

        /// <summary>
        /// The sandbox can call AI Gateway models.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("aiGateway")]
        public object? AiGateway { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateSandboxesV4RequestCredentials" /> class.
        /// </summary>
        /// <param name="npm">
        /// The sandbox can install the team's private npm packages.
        /// </param>
        /// <param name="aiGateway">
        /// The sandbox can call AI Gateway models.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateSandboxesV4RequestCredentials(
            object? npm,
            object? aiGateway)
        {
            this.Npm = npm;
            this.AiGateway = aiGateway;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateSandboxesV4RequestCredentials" /> class.
        /// </summary>
        public CreateSandboxesV4RequestCredentials()
        {
        }

    }
}