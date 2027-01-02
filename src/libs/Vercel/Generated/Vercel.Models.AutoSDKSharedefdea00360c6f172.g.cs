
#nullable enable

namespace Vercel
{
    /// <summary>
    /// The microfrontends for the alias including the routing configuration
    /// </summary>
    public sealed partial class AutoSDKSharedefdea00360c6f172
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("applications")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.AutoSDKShared82df63ae69e9ea93JsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vercel.AutoSDKShared82df63ae69e9ea93 Applications { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("defaultApp")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vercel.AutoSDKSharedefdea00360c6f172DefaultApp DefaultApp { get; set; }

        /// <summary>
        /// Set on the aliases of a child project that protects its production domains. The default app's Standard Protection then protects every path of the alias, including the paths served by other projects in the group.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("inheritStandardProtectionAsAll")]
        public bool? InheritStandardProtectionAsAll { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoSDKSharedefdea00360c6f172" /> class.
        /// </summary>
        /// <param name="applications"></param>
        /// <param name="defaultApp"></param>
        /// <param name="inheritStandardProtectionAsAll">
        /// Set on the aliases of a child project that protects its production domains. The default app's Standard Protection then protects every path of the alias, including the paths served by other projects in the group.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AutoSDKSharedefdea00360c6f172(
            global::Vercel.AutoSDKShared82df63ae69e9ea93 applications,
            global::Vercel.AutoSDKSharedefdea00360c6f172DefaultApp defaultApp,
            bool? inheritStandardProtectionAsAll)
        {
            this.Applications = applications;
            this.DefaultApp = defaultApp ?? throw new global::System.ArgumentNullException(nameof(defaultApp));
            this.InheritStandardProtectionAsAll = inheritStandardProtectionAsAll;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoSDKSharedefdea00360c6f172" /> class.
        /// </summary>
        public AutoSDKSharedefdea00360c6f172()
        {
        }

    }
}