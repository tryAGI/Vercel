
#nullable enable

namespace Vercel
{
    /// <summary>
    /// The team's own SAML Single Sign-On configuration. Absent when the team has none. A team can keep its own configuration while `ssoMode` or `dsyncMode` is `organization`.
    /// </summary>
    public sealed partial class OrganizationTeamListItemSaml
    {
        /// <summary>
        /// The team's own Single Sign-On connection, if it has one.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("connection")]
        public global::Vercel.OrganizationTeamListItemSamlConnection? Connection { get; set; }

        /// <summary>
        /// The team's own Directory Sync directory, if it has one.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("directory")]
        public global::Vercel.OrganizationTeamListItemSamlDirectory? Directory { get; set; }

        /// <summary>
        /// Whether the team's own configuration requires members to sign in with SAML.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("enforced")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool Enforced { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="OrganizationTeamListItemSaml" /> class.
        /// </summary>
        /// <param name="enforced">
        /// Whether the team's own configuration requires members to sign in with SAML.
        /// </param>
        /// <param name="connection">
        /// The team's own Single Sign-On connection, if it has one.
        /// </param>
        /// <param name="directory">
        /// The team's own Directory Sync directory, if it has one.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public OrganizationTeamListItemSaml(
            bool enforced,
            global::Vercel.OrganizationTeamListItemSamlConnection? connection,
            global::Vercel.OrganizationTeamListItemSamlDirectory? directory)
        {
            this.Connection = connection;
            this.Directory = directory;
            this.Enforced = enforced;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="OrganizationTeamListItemSaml" /> class.
        /// </summary>
        public OrganizationTeamListItemSaml()
        {
        }

    }
}