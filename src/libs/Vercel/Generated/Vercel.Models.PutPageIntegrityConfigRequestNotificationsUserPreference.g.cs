
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class PutPageIntegrityConfigRequestNotificationsUserPreference
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("userId")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string UserId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("subscribed")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool Subscribed { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PutPageIntegrityConfigRequestNotificationsUserPreference" /> class.
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="subscribed"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PutPageIntegrityConfigRequestNotificationsUserPreference(
            string userId,
            bool subscribed)
        {
            this.UserId = userId ?? throw new global::System.ArgumentNullException(nameof(userId));
            this.Subscribed = subscribed;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PutPageIntegrityConfigRequestNotificationsUserPreference" /> class.
        /// </summary>
        public PutPageIntegrityConfigRequestNotificationsUserPreference()
        {
        }

    }
}