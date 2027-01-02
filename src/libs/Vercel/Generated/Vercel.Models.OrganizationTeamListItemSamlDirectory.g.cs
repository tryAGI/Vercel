
#nullable enable

namespace Vercel
{
    /// <summary>
    /// The team's own Directory Sync directory, if it has one.
    /// </summary>
    public sealed partial class OrganizationTeamListItemSamlDirectory
    {
        /// <summary>
        /// Current state of the directory, for example `active`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("state")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string State { get; set; }

        /// <summary>
        /// Whether Directory Sync events are processed. Absent for directories connected before this state existed, which behave as `ACTIVE`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("syncState")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.OrganizationTeamListItemSamlDirectorySyncStateJsonConverter))]
        public global::Vercel.OrganizationTeamListItemSamlDirectorySyncState? SyncState { get; set; }

        /// <summary>
        /// The directory provider type, for example `okta scim v2.0`.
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
        /// Initializes a new instance of the <see cref="OrganizationTeamListItemSamlDirectory" /> class.
        /// </summary>
        /// <param name="state">
        /// Current state of the directory, for example `active`.
        /// </param>
        /// <param name="type">
        /// The directory provider type, for example `okta scim v2.0`.
        /// </param>
        /// <param name="syncState">
        /// Whether Directory Sync events are processed. Absent for directories connected before this state existed, which behave as `ACTIVE`.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public OrganizationTeamListItemSamlDirectory(
            string state,
            string type,
            global::Vercel.OrganizationTeamListItemSamlDirectorySyncState? syncState)
        {
            this.State = state ?? throw new global::System.ArgumentNullException(nameof(state));
            this.SyncState = syncState;
            this.Type = type ?? throw new global::System.ArgumentNullException(nameof(type));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="OrganizationTeamListItemSamlDirectory" /> class.
        /// </summary>
        public OrganizationTeamListItemSamlDirectory()
        {
        }

    }
}