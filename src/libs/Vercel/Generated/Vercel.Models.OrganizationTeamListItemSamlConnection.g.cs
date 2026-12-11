
#nullable enable

namespace Vercel
{
    /// <summary>
    /// The team's own Single Sign-On connection, if it has one.
    /// </summary>
    public sealed partial class OrganizationTeamListItemSamlConnection
    {
        /// <summary>
        /// Current state of the connection, for example `active`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("state")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string State { get; set; }

        /// <summary>
        /// The Identity Provider type, for example `OktaSAML`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Type { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="OrganizationTeamListItemSamlConnection" /> class.
        /// </summary>
        /// <param name="state">
        /// Current state of the connection, for example `active`.
        /// </param>
        /// <param name="type">
        /// The Identity Provider type, for example `OktaSAML`.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public OrganizationTeamListItemSamlConnection(
            string state,
            string type)
        {
            this.State = state ?? throw new global::System.ArgumentNullException(nameof(state));
            this.Type = type ?? throw new global::System.ArgumentNullException(nameof(type));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="OrganizationTeamListItemSamlConnection" /> class.
        /// </summary>
        public OrganizationTeamListItemSamlConnection()
        {
        }

    }
}