
#nullable enable

namespace Vercel
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AutoSDKSharedf1ca910b1cbfa70dInternalRouteVariant2HaVariant1
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("key")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.AutoSDKSharedf1ca910b1cbfa70dInternalRouteVariant2HaVariant1KeyJsonConverter))]
        public global::Vercel.AutoSDKSharedf1ca910b1cbfa70dInternalRouteVariant2HaVariant1Key Key { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Vercel.JsonConverters.AutoSDKSharedf1ca910b1cbfa70dInternalRouteVariant2HaVariant1TypeJsonConverter))]
        public global::Vercel.AutoSDKSharedf1ca910b1cbfa70dInternalRouteVariant2HaVariant1Type Type { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("value")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vercel.AutoSDKSharedf1ca910b1cbfa70dInternalRouteVariant2HaVariant1Value Value { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoSDKSharedf1ca910b1cbfa70dInternalRouteVariant2HaVariant1" /> class.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="key"></param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AutoSDKSharedf1ca910b1cbfa70dInternalRouteVariant2HaVariant1(
            global::Vercel.AutoSDKSharedf1ca910b1cbfa70dInternalRouteVariant2HaVariant1Value value,
            global::Vercel.AutoSDKSharedf1ca910b1cbfa70dInternalRouteVariant2HaVariant1Key key,
            global::Vercel.AutoSDKSharedf1ca910b1cbfa70dInternalRouteVariant2HaVariant1Type type)
        {
            this.Key = key;
            this.Type = type;
            this.Value = value ?? throw new global::System.ArgumentNullException(nameof(value));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoSDKSharedf1ca910b1cbfa70dInternalRouteVariant2HaVariant1" /> class.
        /// </summary>
        public AutoSDKSharedf1ca910b1cbfa70dInternalRouteVariant2HaVariant1()
        {
        }

    }
}