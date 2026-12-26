
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Optional generic metadata for the API key. The accepted shape depends on the key's `purpose` and is validated on creation; for `ai-gateway` keys this accepts `environment` and `budgetGroupId`. `budgetGroupId` is the ID of a budget group in the key's team (`grp_` followed by a 26-character ULID). Once group budgets are on for the team, the key's spend counts toward that group's budget, in addition to the key's other budgets. A change to a key's group can take a few minutes to apply. Setting it requires permission to manage AI Gateway budgets, the group must exist and not be archived, and it can't be set when `exchange` is true.
    /// </summary>
    public sealed partial class CreateApiKeysRequestMetadata
    {

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

    }
}