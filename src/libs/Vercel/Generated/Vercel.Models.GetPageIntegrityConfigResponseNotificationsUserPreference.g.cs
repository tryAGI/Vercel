
#nullable enable

namespace Vercel
{
    /// <summary>
    /// Per-user notification preferences.
    /// </summary>
    public sealed partial class GetPageIntegrityConfigResponseNotificationsUserPreference
    {
        /// <summary>
        /// Whether this user is subscribed to Page Integrity events for the project. `true` is an explicit opt-in (overrides default-no for non-owners). `false` is an explicit opt-out (overrides autosubscribe-owners). Channel choice (email / push / in-app) lives in the user's team-level Knock preferences, not here.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("subscribed")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool Subscribed { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("userId")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string UserId { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetPageIntegrityConfigResponseNotificationsUserPreference" /> class.
        /// </summary>
        /// <param name="subscribed">
        /// Whether this user is subscribed to Page Integrity events for the project. `true` is an explicit opt-in (overrides default-no for non-owners). `false` is an explicit opt-out (overrides autosubscribe-owners). Channel choice (email / push / in-app) lives in the user's team-level Knock preferences, not here.
        /// </param>
        /// <param name="userId"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetPageIntegrityConfigResponseNotificationsUserPreference(
            bool subscribed,
            string userId)
        {
            this.Subscribed = subscribed;
            this.UserId = userId ?? throw new global::System.ArgumentNullException(nameof(userId));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetPageIntegrityConfigResponseNotificationsUserPreference" /> class.
        /// </summary>
        public GetPageIntegrityConfigResponseNotificationsUserPreference()
        {
        }

    }
}