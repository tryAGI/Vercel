
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class GetMicrofrontendsGroupsResponseGroupProject
    {
        /// <summary>
        /// The project's avatar. - `string` — the SHA1 hash of an uploaded image; serve those bytes. - `null` — auto-detection ran and found no usable favicon; do not retry. - `undefined` — no detection attempt has happened yet. Both `null` and `undefined` render the same way: fall through to the generated default in `www-avatar`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("avatar")]
        public string? Avatar { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("avatarDarkMode")]
        public string? AvatarDarkMode { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("framework")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.GetMicrofrontendsGroupsResponseGroupProjectFrameworkJsonConverter))]
        public global::Vercel.GetMicrofrontendsGroupsResponseGroupProjectFramework? Framework { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("link")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.OneOfJsonConverter<global::Vercel.GetMicrofrontendsGroupsResponseGroupProjectLinkVariant1, global::Vercel.GetMicrofrontendsGroupsResponseGroupProjectLinkVariant2, global::Vercel.GetMicrofrontendsGroupsResponseGroupProjectLinkVariant3, global::Vercel.GetMicrofrontendsGroupsResponseGroupProjectLinkVariant4, global::Vercel.GetMicrofrontendsGroupsResponseGroupProjectLinkVariant5, global::Vercel.GetMicrofrontendsGroupsResponseGroupProjectLinkVariant6, global::Vercel.GetMicrofrontendsGroupsResponseGroupProjectLinkVariant7, global::Vercel.GetMicrofrontendsGroupsResponseGroupProjectLinkVariant8, global::Vercel.GetMicrofrontendsGroupsResponseGroupProjectLinkVariant9>))]
        public global::Vercel.OneOf<global::Vercel.GetMicrofrontendsGroupsResponseGroupProjectLinkVariant1, global::Vercel.GetMicrofrontendsGroupsResponseGroupProjectLinkVariant2, global::Vercel.GetMicrofrontendsGroupsResponseGroupProjectLinkVariant3, global::Vercel.GetMicrofrontendsGroupsResponseGroupProjectLinkVariant4, global::Vercel.GetMicrofrontendsGroupsResponseGroupProjectLinkVariant5, global::Vercel.GetMicrofrontendsGroupsResponseGroupProjectLinkVariant6, global::Vercel.GetMicrofrontendsGroupsResponseGroupProjectLinkVariant7, global::Vercel.GetMicrofrontendsGroupsResponseGroupProjectLinkVariant8, global::Vercel.GetMicrofrontendsGroupsResponseGroupProjectLinkVariant9>? Link { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("microfrontends")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.OneOfJsonConverter<global::Vercel.GetMicrofrontendsGroupsResponseGroupProjectMicrofrontends, global::Vercel.AutoSDKShared0273d1b15712b16b>))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vercel.OneOf<global::Vercel.GetMicrofrontendsGroupsResponseGroupProjectMicrofrontends, global::Vercel.AutoSDKShared0273d1b15712b16b> Microfrontends { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("rootDirectory")]
        public string? RootDirectory { get; set; }

        /// <summary>
        /// package tier for the project. Undefined when no package applies.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tier")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.GetMicrofrontendsGroupsResponseGroupProjectTierJsonConverter))]
        public global::Vercel.GetMicrofrontendsGroupsResponseGroupProjectTier? Tier { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetMicrofrontendsGroupsResponseGroupProject" /> class.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="microfrontends"></param>
        /// <param name="name"></param>
        /// <param name="avatar">
        /// The project's avatar. - `string` — the SHA1 hash of an uploaded image; serve those bytes. - `null` — auto-detection ran and found no usable favicon; do not retry. - `undefined` — no detection attempt has happened yet. Both `null` and `undefined` render the same way: fall through to the generated default in `www-avatar`.
        /// </param>
        /// <param name="avatarDarkMode"></param>
        /// <param name="framework"></param>
        /// <param name="link"></param>
        /// <param name="rootDirectory"></param>
        /// <param name="tier">
        /// package tier for the project. Undefined when no package applies.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetMicrofrontendsGroupsResponseGroupProject(
            string id,
            global::Vercel.OneOf<global::Vercel.GetMicrofrontendsGroupsResponseGroupProjectMicrofrontends, global::Vercel.AutoSDKShared0273d1b15712b16b> microfrontends,
            string name,
            string? avatar,
            string? avatarDarkMode,
            global::Vercel.GetMicrofrontendsGroupsResponseGroupProjectFramework? framework,
            global::Vercel.OneOf<global::Vercel.GetMicrofrontendsGroupsResponseGroupProjectLinkVariant1, global::Vercel.GetMicrofrontendsGroupsResponseGroupProjectLinkVariant2, global::Vercel.GetMicrofrontendsGroupsResponseGroupProjectLinkVariant3, global::Vercel.GetMicrofrontendsGroupsResponseGroupProjectLinkVariant4, global::Vercel.GetMicrofrontendsGroupsResponseGroupProjectLinkVariant5, global::Vercel.GetMicrofrontendsGroupsResponseGroupProjectLinkVariant6, global::Vercel.GetMicrofrontendsGroupsResponseGroupProjectLinkVariant7, global::Vercel.GetMicrofrontendsGroupsResponseGroupProjectLinkVariant8, global::Vercel.GetMicrofrontendsGroupsResponseGroupProjectLinkVariant9>? link,
            string? rootDirectory,
            global::Vercel.GetMicrofrontendsGroupsResponseGroupProjectTier? tier)
        {
            this.Avatar = avatar;
            this.AvatarDarkMode = avatarDarkMode;
            this.Framework = framework;
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.Link = link;
            this.Microfrontends = microfrontends;
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.RootDirectory = rootDirectory;
            this.Tier = tier;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetMicrofrontendsGroupsResponseGroupProject" /> class.
        /// </summary>
        public GetMicrofrontendsGroupsResponseGroupProject()
        {
        }

    }
}