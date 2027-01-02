
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class GetPageIntegrityConfigResponseNotifications
    {
        /// <summary>
        /// When true, automatically subscribe all team owners to notifications.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("autosubscribeOwners")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool AutosubscribeOwners { get; set; }

        /// <summary>
        /// When false, suppress the `page-integrity-new-connect-src` notification for this project. Connect-src inventory collection and the dashboard are unaffected, and other notification types are not affected by this field. Absent means true.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("connectSrcEnabled")]
        public bool? ConnectSrcEnabled { get; set; }

        /// <summary>
        /// When true, notify recipients on Page Integrity events for this project.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("enabled")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool Enabled { get; set; }

        /// <summary>
        /// Per-user notification preferences.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("userPreferences")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Vercel.GetPageIntegrityConfigResponseNotificationsUserPreference> UserPreferences { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetPageIntegrityConfigResponseNotifications" /> class.
        /// </summary>
        /// <param name="autosubscribeOwners">
        /// When true, automatically subscribe all team owners to notifications.
        /// </param>
        /// <param name="enabled">
        /// When true, notify recipients on Page Integrity events for this project.
        /// </param>
        /// <param name="userPreferences">
        /// Per-user notification preferences.
        /// </param>
        /// <param name="connectSrcEnabled">
        /// When false, suppress the `page-integrity-new-connect-src` notification for this project. Connect-src inventory collection and the dashboard are unaffected, and other notification types are not affected by this field. Absent means true.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetPageIntegrityConfigResponseNotifications(
            bool autosubscribeOwners,
            bool enabled,
            global::System.Collections.Generic.IList<global::Vercel.GetPageIntegrityConfigResponseNotificationsUserPreference> userPreferences,
            bool? connectSrcEnabled)
        {
            this.AutosubscribeOwners = autosubscribeOwners;
            this.ConnectSrcEnabled = connectSrcEnabled;
            this.Enabled = enabled;
            this.UserPreferences = userPreferences ?? throw new global::System.ArgumentNullException(nameof(userPreferences));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetPageIntegrityConfigResponseNotifications" /> class.
        /// </summary>
        public GetPageIntegrityConfigResponseNotifications()
        {
        }

    }
}