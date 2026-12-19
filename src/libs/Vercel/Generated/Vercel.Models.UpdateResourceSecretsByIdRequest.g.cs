
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class UpdateResourceSecretsByIdRequest
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("secrets")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Vercel.UpdateResourceSecretsByIdRequestSecret> Secrets { get; set; }

        /// <summary>
        /// If true, will only overwrite the provided secrets instead of replacing all secrets.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("partial")]
        public bool? Partial { get; set; }

        /// <summary>
        /// Names of secrets to remove from the resource. Requires `partial: true`. The listed secrets are removed and all other existing secrets are kept. A name cannot be in both `secrets` and `removeSecrets`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("removeSecrets")]
        public global::System.Collections.Generic.IList<string>? RemoveSecrets { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateResourceSecretsByIdRequest" /> class.
        /// </summary>
        /// <param name="secrets"></param>
        /// <param name="partial">
        /// If true, will only overwrite the provided secrets instead of replacing all secrets.
        /// </param>
        /// <param name="removeSecrets">
        /// Names of secrets to remove from the resource. Requires `partial: true`. The listed secrets are removed and all other existing secrets are kept. A name cannot be in both `secrets` and `removeSecrets`.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UpdateResourceSecretsByIdRequest(
            global::System.Collections.Generic.IList<global::Vercel.UpdateResourceSecretsByIdRequestSecret> secrets,
            bool? partial,
            global::System.Collections.Generic.IList<string>? removeSecrets)
        {
            this.Secrets = secrets ?? throw new global::System.ArgumentNullException(nameof(secrets));
            this.Partial = partial;
            this.RemoveSecrets = removeSecrets;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateResourceSecretsByIdRequest" /> class.
        /// </summary>
        public UpdateResourceSecretsByIdRequest()
        {
        }

    }
}