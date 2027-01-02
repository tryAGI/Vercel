
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class PutPageIntegrityConfigRequestNotifications
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("enabled")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool Enabled { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("autosubscribeOwners")]
        public bool? AutosubscribeOwners { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("connectSrcEnabled")]
        public bool? ConnectSrcEnabled { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("userPreferences")]
        public global::System.Collections.Generic.IList<global::Vercel.PutPageIntegrityConfigRequestNotificationsUserPreference>? UserPreferences { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PutPageIntegrityConfigRequestNotifications" /> class.
        /// </summary>
        /// <param name="enabled"></param>
        /// <param name="autosubscribeOwners"></param>
        /// <param name="connectSrcEnabled"></param>
        /// <param name="userPreferences"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PutPageIntegrityConfigRequestNotifications(
            bool enabled,
            bool? autosubscribeOwners,
            bool? connectSrcEnabled,
            global::System.Collections.Generic.IList<global::Vercel.PutPageIntegrityConfigRequestNotificationsUserPreference>? userPreferences)
        {
            this.Enabled = enabled;
            this.AutosubscribeOwners = autosubscribeOwners;
            this.ConnectSrcEnabled = connectSrcEnabled;
            this.UserPreferences = userPreferences;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PutPageIntegrityConfigRequestNotifications" /> class.
        /// </summary>
        public PutPageIntegrityConfigRequestNotifications()
        {
        }

    }
}