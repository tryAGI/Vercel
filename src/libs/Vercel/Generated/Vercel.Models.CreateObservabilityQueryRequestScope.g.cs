
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Owner or project scope for the query. For a team: {"type":"owner","ownerId":"team_xxx"}. For one project: {"type":"project","ownerId":"team_xxx","projectIds":["prj_xxx"]}, where projectIds has one project ID or name. ownerId is the ID of the team of the request.
    /// </summary>
    public sealed partial class CreateObservabilityQueryRequestScope
    {

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

    }
}