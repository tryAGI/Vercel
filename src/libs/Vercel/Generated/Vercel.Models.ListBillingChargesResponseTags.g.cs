
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Charge metadata including the Vercel ProjectId and ProjectName information<br/>
    /// Example: {"ProjectId":"prj_12HKQaOmR5t5Uy6vdcQsNIiZgHGB","ProjectName":"my-app"}
    /// </summary>
    public sealed partial class ListBillingChargesResponseTags
    {

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

    }
}