
#nullable enable

namespace Vercel
{
    /// <summary>
    /// TLD-specific contact information. Required when the [Get contact info schema](https://vercel.com/docs/rest-api/reference/endpoints/domains-registrar/get-contact-info-schema) endpoint returns fields for the domain. This is an object keyed by TLD without the leading dot (for example `ca` for `example.ca`), with one entry for each TLD in the request that requires additional fields. Each entry holds the field values for that TLD as strings and must include every field that endpoint marks as required, including fields that are also standard contact fields such as `firstName` or `email`: values are not copied from the top-level contact information. Fields nested under an option are required only when that option is selected. The request fails with `additional_contact_info_required` when the entry for a TLD is missing, and with `invalid_additional_contact_info` when a field in the entry is missing or invalid. The example shows an entry for a `.ca` domain.<br/>
    /// Example: {"ca":{"firstName":"Jane","lastName":"Doe","email":"jane.doe@example.com","phone":"\u002B16135550123","address1":"123 Example Street","city":"Ottawa","state":"CA-ON","zip":"K1A 0B1","country":"CA","legal_type":"CCT","lang_pref":"EN"}}
    /// </summary>
    public sealed partial class AutoSDKShared3b3db00d710e39e9Additional
    {

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

    }
}